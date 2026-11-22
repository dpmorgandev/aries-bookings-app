using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C2: the ten tools the model is offered, every schema strict, closed and with every property required.
/// Members are sent only the tools marked M (the admin tools are left out); a tool that is called anyway meets its use
/// case's own role check (AGENT-2). The definitions equal <c>assistant-tools.approved.json</c> (C12.3).
/// </summary>
public static class ToolCatalog
{
    public const string SearchAvailability = "search_availability";
    public const string FindResources = "find_resources";
    public const string ListMyBookings = "list_my_bookings";
    public const string ProposeBooking = "propose_booking";
    public const string ProposeBookingChange = "propose_booking_change";
    public const string ProposeCancellation = "propose_cancellation";
    public const string GetUtilisation = "get_utilisation";
    public const string GetUtilisationInsights = "get_utilisation_insights";
    public const string FindUsers = "find_users";
    public const string SearchActivity = "search_activity";

    private static readonly IReadOnlyList<ToolDefinition> All =
    [
        new(
            SearchAvailability,
            "Find the rooms or cars that are free for a slot and that this person may book under every rule. Use it before proposing a booking; never guess availability. Returns at most 10 results, smallest first.",
            """
            {
              "type": "object",
              "properties": {
                "type": {
                  "type": "string",
                  "enum": [
                    "Room",
                    "Car"
                  ],
                  "description": "What to book: Room or Car."
                },
                "startLocal": {
                  "type": "string",
                  "description": "The start in office time (Europe/London) as YYYY-MM-DDTHH:mm, on a quarter hour."
                },
                "endLocal": {
                  "type": "string",
                  "description": "The end in office time (Europe/London) as YYYY-MM-DDTHH:mm, after the start."
                },
                "attendees": {
                  "type": "integer",
                  "description": "How many people, 1 or more."
                },
                "features": {
                  "type": "array",
                  "items": {
                    "type": "string",
                    "enum": [
                      "Screen",
                      "VideoConference",
                      "Whiteboard"
                    ]
                  },
                  "description": "The room features needed. An empty list for none, and always for a car."
                }
              },
              "required": [
                "type",
                "startLocal",
                "endLocal",
                "attendees",
                "features"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            FindResources,
            "Look up rooms and cars by name or type, to learn their ids, seats and location. Returns at most 20.",
            """
            {
              "type": "object",
              "properties": {
                "name": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "description": "Part of the name, or null for any."
                },
                "type": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "enum": [
                    "Room",
                    "Car",
                    null
                  ],
                  "description": "Room, Car, or null for both."
                }
              },
              "required": [
                "name",
                "type"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            ListMyBookings,
            "List this person's own bookings between two office dates, to find one to change or cancel. Returns at most 20.",
            """
            {
              "type": "object",
              "properties": {
                "fromDate": {
                  "type": "string",
                  "description": "The first office date (Europe/London) as YYYY-MM-DD."
                },
                "toDate": {
                  "type": "string",
                  "description": "The last office date (Europe/London) as YYYY-MM-DD, included."
                },
                "includeCancelled": {
                  "type": "boolean",
                  "description": "True to include cancelled bookings."
                }
              },
              "required": [
                "fromDate",
                "toDate",
                "includeCancelled"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            ProposeBooking,
            "Check a new booking against every rule and, if it passes, propose it. This books nothing: the person presses Confirm. On ok: false, explain each rule ID and offer the alternatives.",
            """
            {
              "type": "object",
              "properties": {
                "resource": {
                  "type": "string",
                  "description": "The room or car: a ref from find_resources in this conversation (R1, R2, …), or its id from search_availability."
                },
                "startLocal": {
                  "type": "string",
                  "description": "The start in office time (Europe/London) as YYYY-MM-DDTHH:mm, on a quarter hour."
                },
                "endLocal": {
                  "type": "string",
                  "description": "The end in office time (Europe/London) as YYYY-MM-DDTHH:mm, after the start."
                },
                "attendees": {
                  "type": "integer",
                  "description": "How many people, 1 or more."
                },
                "title": {
                  "type": "string",
                  "description": "A short title for the booking."
                },
                "catering": {
                  "type": [
                    "object",
                    "null"
                  ],
                  "properties": {
                    "itemId": {
                      "type": "string",
                      "description": "The catering menu item's id."
                    },
                    "headcount": {
                      "type": "integer",
                      "description": "How many people to cater for."
                    },
                    "notes": {
                      "type": [
                        "string",
                        "null"
                      ],
                      "description": "Notes for the caterer, or null."
                    }
                  },
                  "required": [
                    "itemId",
                    "headcount",
                    "notes"
                  ],
                  "additionalProperties": false,
                  "description": "Catering for a room booking, or null for none."
                }
              },
              "required": [
                "resource",
                "startLocal",
                "endLocal",
                "attendees",
                "title",
                "catering"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            ProposeBookingChange,
            "Check a change to one of this person's bookings against every rule and, if it passes, propose it. This changes nothing: the person presses Confirm.",
            """
            {
              "type": "object",
              "properties": {
                "bookingId": {
                  "type": "string",
                  "description": "The booking's id, from list_my_bookings."
                },
                "startLocal": {
                  "type": "string",
                  "description": "The new start in office time (Europe/London) as YYYY-MM-DDTHH:mm, on a quarter hour."
                },
                "endLocal": {
                  "type": "string",
                  "description": "The new end in office time (Europe/London) as YYYY-MM-DDTHH:mm, after the start."
                },
                "attendees": {
                  "type": "integer",
                  "description": "How many people, 1 or more."
                },
                "title": {
                  "type": "string",
                  "description": "The booking's title."
                }
              },
              "required": [
                "bookingId",
                "startLocal",
                "endLocal",
                "attendees",
                "title"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            ProposeCancellation,
            "Check that one of this person's bookings can be cancelled and, if so, propose it. This cancels nothing: the person presses Confirm.",
            """
            {
              "type": "object",
              "properties": {
                "bookingId": {
                  "type": "string",
                  "description": "The booking's id, from list_my_bookings."
                },
                "reason": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "description": "Why it is cancelled, or null."
                }
              },
              "required": [
                "bookingId",
                "reason"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            GetUtilisation,
            "Admins only. Utilisation per room or car between two office dates: booked hours over available hours inside opening hours, cancelled bookings excluded. Cite rows by their ref, e.g. [U1].",
            """
            {
              "type": "object",
              "properties": {
                "fromDate": {
                  "type": "string",
                  "description": "The first office date (Europe/London) as YYYY-MM-DD."
                },
                "toDate": {
                  "type": "string",
                  "description": "The last office date (Europe/London) as YYYY-MM-DD, included."
                },
                "type": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "enum": [
                    "Room",
                    "Car",
                    null
                  ],
                  "description": "Room, Car, or null for both."
                }
              },
              "required": [
                "fromDate",
                "toDate",
                "type"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            GetUtilisationInsights,
            "Admins only. The most and least used rooms or cars, the peak hours, and those booked but half empty, between two office dates.",
            """
            {
              "type": "object",
              "properties": {
                "fromDate": {
                  "type": "string",
                  "description": "The first office date (Europe/London) as YYYY-MM-DD."
                },
                "toDate": {
                  "type": "string",
                  "description": "The last office date (Europe/London) as YYYY-MM-DD, included."
                },
                "type": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "enum": [
                    "Room",
                    "Car",
                    null
                  ],
                  "description": "Room, Car, or null for both."
                }
              },
              "required": [
                "fromDate",
                "toDate",
                "type"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            FindUsers,
            "Admins only. Look up people by name, to learn their ids for an activity question. Returns at most 10.",
            """
            {
              "type": "object",
              "properties": {
                "name": {
                  "type": "string",
                  "description": "Part of the person's name."
                }
              },
              "required": [
                "name"
              ],
              "additionalProperties": false
            }
            """,
            true),
        new(
            SearchActivity,
            "Read the activity history (who changed what, when and why), newest first. A member sees only their own. Read-only. Returns at most 20 entries; cite them by their ref, e.g. [A1].",
            """
            {
              "type": "object",
              "properties": {
                "userId": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "description": "Only entries by or for this person (an id from find_users), or null."
                },
                "entityType": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "enum": [
                    "User",
                    "Resource",
                    "Constraint",
                    "Booking",
                    "Block",
                    "CateringOrder",
                    "CateringItem",
                    null
                  ],
                  "description": "Only entries about this kind of thing, or null."
                },
                "entityId": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "description": "Only entries about this booking, room or car (its id), or null."
                },
                "action": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "description": "Only this action, e.g. booking.cancelled, or null."
                },
                "channel": {
                  "type": [
                    "string",
                    "null"
                  ],
                  "enum": [
                    "Ui",
                    "Api",
                    "Assistant",
                    "System",
                    null
                  ],
                  "description": "Only entries made through this channel, or null."
                },
                "fromDate": {
                  "type": "string",
                  "description": "The first office date (Europe/London) as YYYY-MM-DD."
                },
                "toDate": {
                  "type": "string",
                  "description": "The last office date (Europe/London) as YYYY-MM-DD, included."
                }
              },
              "required": [
                "userId",
                "entityType",
                "entityId",
                "action",
                "channel",
                "fromDate",
                "toDate"
              ],
              "additionalProperties": false
            }
            """,
            true),
    ];

    private static readonly IReadOnlyList<ToolDefinition> MemberTools =
        [.. All.Where(tool => tool.Name is not (GetUtilisation or GetUtilisationInsights or FindUsers))];

    public static IReadOnlyList<ToolDefinition> For(Role role) => role == Role.Admin ? All : MemberTools;
}
