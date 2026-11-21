// F6 web test data (UTIL-1..4, AUDIT-2, API-4, CON-9): the design fixture's rows as api-contract C8.6, C8.7, C8.8 and
// C9 shapes. Every value is docs/design/fixture/seed.json's, derived.json's or a variant's, copied from them. derived.json
// is "design estimate: the API is the truth": these are what a mock answers with, never what the screen computes.
// Test data only: no app code imports this.

/** The last 4 full weeks before the design now (Mon 23/11/2026 10:00 London), as filter dates (C1.4) and as UX-1
 * shows them (derived.json's period). */
export const PERIOD = { from: '2026-10-26', to: '2026-11-22', fromShown: '26/10/2026', toShown: '22/11/2026' } as const;

export const ids = {
  priya: "00000000-0000-4000-8000-100000000001",
  sam: "00000000-0000-4000-8000-100000000002",
  maya: "00000000-0000-4000-8000-100000000003",
  jordan: "00000000-0000-4000-8000-100000000004",
  tom: "00000000-0000-4000-8000-100000000005",
  aisha: "00000000-0000-4000-8000-100000000006",
  ben: "00000000-0000-4000-8000-100000000007",
  lucy: "00000000-0000-4000-8000-100000000008",
  boardRoom: "00000000-0000-4000-8000-200000000001",
  thames: "00000000-0000-4000-8000-200000000002",
  kew: "00000000-0000-4000-8000-200000000003",
  hampstead: "00000000-0000-4000-8000-200000000004",
  focusPod1: "00000000-0000-4000-8000-200000000005",
  focusPod2: "00000000-0000-4000-8000-200000000006",
  poolCar1: "00000000-0000-4000-8000-200000000007",
  poolCar2: "00000000-0000-4000-8000-200000000008",
  van: "00000000-0000-4000-8000-200000000009"
} as const;

/** `GET /api/users` (Admin): every seed user, Lucy Evans deactivated, in seed order. */
export const allUsers = [
  {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah",
    email: "priya.shah@example.com",
    role: "Admin",
    isDriver: false,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000002",
    name: "Sam Okafor",
    email: "sam.okafor@example.com",
    role: "Member",
    isDriver: true,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000003",
    name: "Maya Chen",
    email: "maya.chen@example.com",
    role: "Member",
    isDriver: true,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000004",
    name: "Jordan Lee",
    email: "jordan.lee@example.com",
    role: "Member",
    isDriver: false,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000005",
    name: "Tom Hughes",
    email: "tom.hughes@example.com",
    role: "Member",
    isDriver: false,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000006",
    name: "Aisha Rahman",
    email: "aisha.rahman@example.com",
    role: "Member",
    isDriver: false,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000007",
    name: "Ben Carter",
    email: "ben.carter@example.com",
    role: "Member",
    isDriver: false,
    active: true
  },
  {
    id: "00000000-0000-4000-8000-100000000008",
    name: "Lucy Evans",
    email: "lucy.evans@example.com",
    role: "Member",
    isDriver: false,
    active: false
  }
];

/** `GET /api/resources`: every seed resource, in seed order. */
export const allResources = [
  {
    id: "00000000-0000-4000-8000-200000000001",
    name: "Board Room",
    type: "Room",
    location: "London office",
    description: "L5, 12 seats",
    seats: 12,
    features: [
      "Screen",
      "VideoConference",
      "Whiteboard"
    ],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000002",
    name: "Thames",
    type: "Room",
    location: "London office",
    description: "L4, 8 seats",
    seats: 8,
    features: [
      "Screen",
      "VideoConference"
    ],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000003",
    name: "Kew",
    type: "Room",
    location: "London office",
    description: "L4, 6 seats",
    seats: 6,
    features: [
      "Screen",
      "Whiteboard"
    ],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000004",
    name: "Hampstead",
    type: "Room",
    location: "London office",
    description: "L3, 4 seats",
    seats: 4,
    features: [
      "Screen"
    ],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000005",
    name: "Focus Pod 1",
    type: "Room",
    location: "London office",
    description: "L3, 2 seats",
    seats: 2,
    features: [],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000006",
    name: "Focus Pod 2",
    type: "Room",
    location: "London office",
    description: "L3, 2 seats",
    seats: 2,
    features: [],
    plate: null,
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000007",
    name: "Pool Car 1",
    type: "Car",
    location: "London office",
    description: "5 seats",
    seats: 5,
    features: null,
    plate: "AR24 BKA",
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000008",
    name: "Pool Car 2",
    type: "Car",
    location: "London office",
    description: "5 seats",
    seats: 5,
    features: null,
    plate: "AR24 BKB",
    retired: false
  },
  {
    id: "00000000-0000-4000-8000-200000000009",
    name: "Van",
    type: "Car",
    location: "London office",
    description: "3 seats",
    seats: 3,
    features: null,
    plate: "AR73 VAN",
    retired: false
  }
];

// --- utilisation (api-contract C8.7) ------------------------------------------------------------------------------

/** `GET /api/utilisation?from=2026-10-26&to=2026-11-22`: derived.json's nine rows. */
export const utilisation = [
  {
    resourceId: "00000000-0000-4000-8000-200000000001",
    resourceName: "Board Room",
    type: "Room",
    availableHours: 220,
    bookedHours: 122.5,
    utilisation: 0.557,
    seatUtilisation: 0.269,
    bookingCount: 63
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000002",
    resourceName: "Thames",
    type: "Room",
    availableHours: 220,
    bookedHours: 86.5,
    utilisation: 0.393,
    seatUtilisation: 0.707,
    bookingCount: 49
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000003",
    resourceName: "Kew",
    type: "Room",
    availableHours: 220,
    bookedHours: 70,
    utilisation: 0.318,
    seatUtilisation: 0.66,
    bookingCount: 40
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000004",
    resourceName: "Hampstead",
    type: "Room",
    availableHours: 220,
    bookedHours: 16,
    utilisation: 0.073,
    seatUtilisation: 0.703,
    bookingCount: 16
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000005",
    resourceName: "Focus Pod 1",
    type: "Room",
    availableHours: 220,
    bookedHours: 145,
    utilisation: 0.659,
    seatUtilisation: 0.764,
    bookingCount: 95
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000006",
    resourceName: "Focus Pod 2",
    type: "Room",
    availableHours: 220,
    bookedHours: 134,
    utilisation: 0.609,
    seatUtilisation: 0.757,
    bookingCount: 95
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000007",
    resourceName: "Pool Car 1",
    type: "Car",
    availableHours: 672,
    bookedHours: 39,
    utilisation: 0.058,
    seatUtilisation: 0.641,
    bookingCount: 6
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000008",
    resourceName: "Pool Car 2",
    type: "Car",
    availableHours: 672,
    bookedHours: 25,
    utilisation: 0.037,
    seatUtilisation: 0.672,
    bookingCount: 6
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000009",
    resourceName: "Van",
    type: "Car",
    availableHours: 672,
    bookedHours: 8,
    utilisation: 0.012,
    seatUtilisation: 0.667,
    bookingCount: 1
  }
];

/** `GET /api/utilisation/insights?from=2026-10-26&to=2026-11-22&type=Room`: derived.json's insights. */
export const roomInsights = {
  mostUsed: [
    {
      resourceId: "00000000-0000-4000-8000-200000000005",
      resourceName: "Focus Pod 1",
      type: "Room",
      availableHours: 220,
      bookedHours: 145,
      utilisation: 0.659,
      seatUtilisation: 0.764,
      bookingCount: 95
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000006",
      resourceName: "Focus Pod 2",
      type: "Room",
      availableHours: 220,
      bookedHours: 134,
      utilisation: 0.609,
      seatUtilisation: 0.757,
      bookingCount: 95
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000001",
      resourceName: "Board Room",
      type: "Room",
      availableHours: 220,
      bookedHours: 122.5,
      utilisation: 0.557,
      seatUtilisation: 0.269,
      bookingCount: 63
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000002",
      resourceName: "Thames",
      type: "Room",
      availableHours: 220,
      bookedHours: 86.5,
      utilisation: 0.393,
      seatUtilisation: 0.707,
      bookingCount: 49
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000003",
      resourceName: "Kew",
      type: "Room",
      availableHours: 220,
      bookedHours: 70,
      utilisation: 0.318,
      seatUtilisation: 0.66,
      bookingCount: 40
    }
  ],
  leastUsed: [
    {
      resourceId: "00000000-0000-4000-8000-200000000004",
      resourceName: "Hampstead",
      type: "Room",
      availableHours: 220,
      bookedHours: 16,
      utilisation: 0.073,
      seatUtilisation: 0.703,
      bookingCount: 16
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000003",
      resourceName: "Kew",
      type: "Room",
      availableHours: 220,
      bookedHours: 70,
      utilisation: 0.318,
      seatUtilisation: 0.66,
      bookingCount: 40
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000002",
      resourceName: "Thames",
      type: "Room",
      availableHours: 220,
      bookedHours: 86.5,
      utilisation: 0.393,
      seatUtilisation: 0.707,
      bookingCount: 49
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000001",
      resourceName: "Board Room",
      type: "Room",
      availableHours: 220,
      bookedHours: 122.5,
      utilisation: 0.557,
      seatUtilisation: 0.269,
      bookingCount: 63
    },
    {
      resourceId: "00000000-0000-4000-8000-200000000006",
      resourceName: "Focus Pod 2",
      type: "Room",
      availableHours: 220,
      bookedHours: 134,
      utilisation: 0.609,
      seatUtilisation: 0.757,
      bookingCount: 95
    }
  ],
  peakHours: [
    {
      dayOfWeek: 1,
      hour: 8,
      bookedHours: 4
    },
    {
      dayOfWeek: 1,
      hour: 9,
      bookedHours: 6.75
    },
    {
      dayOfWeek: 1,
      hour: 10,
      bookedHours: 11.5
    },
    {
      dayOfWeek: 1,
      hour: 11,
      bookedHours: 12
    },
    {
      dayOfWeek: 1,
      hour: 12,
      bookedHours: 12.25
    },
    {
      dayOfWeek: 1,
      hour: 13,
      bookedHours: 13.25
    },
    {
      dayOfWeek: 1,
      hour: 14,
      bookedHours: 13.25
    },
    {
      dayOfWeek: 1,
      hour: 15,
      bookedHours: 12.75
    },
    {
      dayOfWeek: 1,
      hour: 16,
      bookedHours: 12
    },
    {
      dayOfWeek: 1,
      hour: 17,
      bookedHours: 10
    },
    {
      dayOfWeek: 1,
      hour: 18,
      bookedHours: 5.25
    },
    {
      dayOfWeek: 2,
      hour: 8,
      bookedHours: 3.75
    },
    {
      dayOfWeek: 2,
      hour: 9,
      bookedHours: 9.5
    },
    {
      dayOfWeek: 2,
      hour: 10,
      bookedHours: 12.75
    },
    {
      dayOfWeek: 2,
      hour: 11,
      bookedHours: 13.75
    },
    {
      dayOfWeek: 2,
      hour: 12,
      bookedHours: 11.75
    },
    {
      dayOfWeek: 2,
      hour: 13,
      bookedHours: 11.5
    },
    {
      dayOfWeek: 2,
      hour: 14,
      bookedHours: 11.75
    },
    {
      dayOfWeek: 2,
      hour: 15,
      bookedHours: 14.5
    },
    {
      dayOfWeek: 2,
      hour: 16,
      bookedHours: 14.5
    },
    {
      dayOfWeek: 2,
      hour: 17,
      bookedHours: 11
    },
    {
      dayOfWeek: 2,
      hour: 18,
      bookedHours: 6.25
    },
    {
      dayOfWeek: 3,
      hour: 8,
      bookedHours: 2
    },
    {
      dayOfWeek: 3,
      hour: 9,
      bookedHours: 9.25
    },
    {
      dayOfWeek: 3,
      hour: 10,
      bookedHours: 13.25
    },
    {
      dayOfWeek: 3,
      hour: 11,
      bookedHours: 15
    },
    {
      dayOfWeek: 3,
      hour: 12,
      bookedHours: 13.5
    },
    {
      dayOfWeek: 3,
      hour: 13,
      bookedHours: 10.25
    },
    {
      dayOfWeek: 3,
      hour: 14,
      bookedHours: 12
    },
    {
      dayOfWeek: 3,
      hour: 15,
      bookedHours: 14
    },
    {
      dayOfWeek: 3,
      hour: 16,
      bookedHours: 11.75
    },
    {
      dayOfWeek: 3,
      hour: 17,
      bookedHours: 7.5
    },
    {
      dayOfWeek: 3,
      hour: 18,
      bookedHours: 4.5
    },
    {
      dayOfWeek: 4,
      hour: 8,
      bookedHours: 4.5
    },
    {
      dayOfWeek: 4,
      hour: 9,
      bookedHours: 7
    },
    {
      dayOfWeek: 4,
      hour: 10,
      bookedHours: 12
    },
    {
      dayOfWeek: 4,
      hour: 11,
      bookedHours: 16.75
    },
    {
      dayOfWeek: 4,
      hour: 12,
      bookedHours: 13.5
    },
    {
      dayOfWeek: 4,
      hour: 13,
      bookedHours: 13
    },
    {
      dayOfWeek: 4,
      hour: 14,
      bookedHours: 12.75
    },
    {
      dayOfWeek: 4,
      hour: 15,
      bookedHours: 14.75
    },
    {
      dayOfWeek: 4,
      hour: 16,
      bookedHours: 13.75
    },
    {
      dayOfWeek: 4,
      hour: 17,
      bookedHours: 10
    },
    {
      dayOfWeek: 4,
      hour: 18,
      bookedHours: 3.5
    },
    {
      dayOfWeek: 5,
      hour: 8,
      bookedHours: 0.75
    },
    {
      dayOfWeek: 5,
      hour: 9,
      bookedHours: 6.5
    },
    {
      dayOfWeek: 5,
      hour: 10,
      bookedHours: 9.25
    },
    {
      dayOfWeek: 5,
      hour: 11,
      bookedHours: 12.75
    },
    {
      dayOfWeek: 5,
      hour: 12,
      bookedHours: 11.5
    },
    {
      dayOfWeek: 5,
      hour: 13,
      bookedHours: 10.5
    },
    {
      dayOfWeek: 5,
      hour: 14,
      bookedHours: 12
    },
    {
      dayOfWeek: 5,
      hour: 15,
      bookedHours: 13.75
    },
    {
      dayOfWeek: 5,
      hour: 16,
      bookedHours: 10
    },
    {
      dayOfWeek: 5,
      hour: 17,
      bookedHours: 13.25
    },
    {
      dayOfWeek: 5,
      hour: 18,
      bookedHours: 5.25
    }
  ],
  halfEmpty: [
    {
      resourceId: "00000000-0000-4000-8000-200000000001",
      resourceName: "Board Room",
      type: "Room",
      availableHours: 220,
      bookedHours: 122.5,
      utilisation: 0.557,
      seatUtilisation: 0.269,
      bookingCount: 63
    }
  ]
};

/** Sat 21/11–Sun 22/11/2026, the signed empty state's period: seed.json has no booking then, so every count is 0. Rooms
 * are open Mon–Fri only (data-model C10), so they have no open hours and no ratio; cars are open 24 h. */
export const weekendRows = [
  {
    resourceId: "00000000-0000-4000-8000-200000000001",
    resourceName: "Board Room",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000002",
    resourceName: "Thames",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000003",
    resourceName: "Kew",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000004",
    resourceName: "Hampstead",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000005",
    resourceName: "Focus Pod 1",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000006",
    resourceName: "Focus Pod 2",
    type: "Room",
    availableHours: 0,
    bookedHours: 0,
    utilisation: null,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000007",
    resourceName: "Pool Car 1",
    type: "Car",
    availableHours: 48,
    bookedHours: 0,
    utilisation: 0,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000008",
    resourceName: "Pool Car 2",
    type: "Car",
    availableHours: 48,
    bookedHours: 0,
    utilisation: 0,
    seatUtilisation: null,
    bookingCount: 0
  },
  {
    resourceId: "00000000-0000-4000-8000-200000000009",
    resourceName: "Van",
    type: "Car",
    availableHours: 48,
    bookedHours: 0,
    utilisation: 0,
    seatUtilisation: null,
    bookingCount: 0
  }
];

export const weekendInsights = { mostUsed: [], leastUsed: [], peakHours: [], halfEmpty: [] };

// --- bookings (api-contract C8.6, C9) ------------------------------------------------------------------------------

export const bookingRows = {
  /** 014: Focus Pod 1, Mon 28/09/2026 08:00–10:00, Priya Shah's, cancelled by her: Meeting moved online. */
  podCancelled: {
  id: "00000000-0000-4000-8000-400000000014",
  kind: "Booking",
  status: "Cancelled",
  resource: {
    id: "00000000-0000-4000-8000-200000000005",
    name: "Focus Pod 1",
    type: "Room",
    seats: 2,
    plate: null
  },
  start: "2026-09-28T07:00:00Z",
  end: "2026-09-28T09:00:00Z",
  attendees: 2,
  title: "Design review",
  catering: null,
  bookedFor: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  bookedBy: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  cancelledAt: "2026-09-27T15:00:00Z",
  cancelledBy: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  cancelReason: "Meeting moved online",
  createdAt: "2026-09-27T07:00:00Z"
},
  /** 005: Board Room, Mon 28/09/2026, Ben Carter's, cancelled by Priya Shah: Client postponed. */
  boardCancelledByPriya: {
  id: "00000000-0000-4000-8000-400000000005",
  kind: "Booking",
  status: "Cancelled",
  resource: {
    id: "00000000-0000-4000-8000-200000000001",
    name: "Board Room",
    type: "Room",
    seats: 12,
    plate: null
  },
  start: "2026-09-28T11:15:00Z",
  end: "2026-09-28T12:15:00Z",
  attendees: 3,
  title: "1:1",
  catering: null,
  bookedFor: {
    id: "00000000-0000-4000-8000-100000000007",
    name: "Ben Carter"
  },
  bookedBy: {
    id: "00000000-0000-4000-8000-100000000007",
    name: "Ben Carter"
  },
  cancelledAt: "2026-09-28T07:15:00Z",
  cancelledBy: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  cancelReason: "Client postponed",
  createdAt: "2026-09-25T11:15:00Z"
},
  /** 828: Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier meeting for 6 (variant cancel-828). */
  benSupplier: {
  id: "00000000-0000-4000-8000-400000000828",
  kind: "Booking",
  status: "Active",
  resource: {
    id: "00000000-0000-4000-8000-200000000002",
    name: "Thames",
    type: "Room",
    seats: 8,
    plate: null
  },
  start: "2026-11-25T15:00:00Z",
  end: "2026-11-25T17:00:00Z",
  attendees: 6,
  title: "Supplier meeting",
  catering: null,
  bookedFor: {
    id: "00000000-0000-4000-8000-100000000007",
    name: "Ben Carter"
  },
  bookedBy: {
    id: "00000000-0000-4000-8000-100000000007",
    name: "Ben Carter"
  },
  cancelledAt: null,
  cancelledBy: null,
  cancelReason: null,
  createdAt: "2026-11-22T10:00:00Z"
},
  /** 821: Board Room, Thu 26/11/2026 14:00–16:00, Aisha Rahman's Design review for 9, Pending (variant reject-pending). */
  aishaPending: {
  id: "00000000-0000-4000-8000-400000000821",
  kind: "Booking",
  status: "Pending",
  resource: {
    id: "00000000-0000-4000-8000-200000000001",
    name: "Board Room",
    type: "Room",
    seats: 12,
    plate: null
  },
  start: "2026-11-26T14:00:00Z",
  end: "2026-11-26T16:00:00Z",
  attendees: 9,
  title: "Design review",
  catering: null,
  bookedFor: {
    id: "00000000-0000-4000-8000-100000000006",
    name: "Aisha Rahman"
  },
  bookedBy: {
    id: "00000000-0000-4000-8000-100000000006",
    name: "Aisha Rahman"
  },
  cancelledAt: null,
  cancelledBy: null,
  cancelReason: null,
  createdAt: "2026-11-22T16:00:00Z"
},
};

/** Variant cancel-828's reason. */
export const CANCEL_REASON = "Client postponed";
/** Variant reject-pending's reason. */
export const REJECT_REASON = "Board Room is held for a client visit then. Book Thames instead.";

// --- activity (api-contract C8.8) ---------------------------------------------------------------------------------

export const entries = {
  /** 968: Priya Shah booked Board Room 03/12/2026 10:00–12:00 for Jordan Lee, in the UI. */
  forJordan: {
  id: 968,
  at: "2026-11-23T09:30:00Z",
  actor: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  onBehalfOf: {
    id: "00000000-0000-4000-8000-100000000004",
    name: "Jordan Lee"
  },
  action: "booking.created",
  entityType: "Booking",
  entityId: "00000000-0000-4000-8000-400000000820",
  entityLabel: "Board Room",
  changes: [
    {
      field: "start",
      before: null,
      after: "2026-12-03T10:00:00Z"
    },
    {
      field: "end",
      before: null,
      after: "2026-12-03T12:00:00Z"
    },
    {
      field: "status",
      before: null,
      after: "Confirmed"
    }
  ],
  reason: null,
  channel: "Ui",
  assistantPrompt: null
},
  /** 967: Sam Okafor booked Hampstead through the assistant, with the message that caused it (AUDIT-4). */
  byAssistant: {
  id: 967,
  at: "2026-11-23T09:13:00Z",
  actor: {
    id: "00000000-0000-4000-8000-100000000002",
    name: "Sam Okafor"
  },
  onBehalfOf: null,
  action: "booking.created",
  entityType: "Booking",
  entityId: "00000000-0000-4000-8000-400000000819",
  entityLabel: "Hampstead",
  changes: [
    {
      field: "start",
      before: null,
      after: "2026-11-25T09:00:00Z"
    },
    {
      field: "end",
      before: null,
      after: "2026-11-25T10:00:00Z"
    },
    {
      field: "status",
      before: null,
      after: "Confirmed"
    }
  ],
  reason: null,
  channel: "Assistant",
  assistantPrompt: "Book Hampstead for me and Ben on Wednesday at 9 for an hour"
},
  /** 966: Aisha Rahman's pending Board Room request, seeded. */
  aishaRequest: {
  id: 966,
  at: "2026-11-22T16:00:00Z",
  actor: {
    id: "00000000-0000-4000-8000-100000000006",
    name: "Aisha Rahman"
  },
  onBehalfOf: null,
  action: "booking.created",
  entityType: "Booking",
  entityId: "00000000-0000-4000-8000-400000000821",
  entityLabel: "Board Room",
  changes: [
    {
      field: "start",
      before: null,
      after: "2026-11-26T14:00:00Z"
    },
    {
      field: "end",
      before: null,
      after: "2026-11-26T16:00:00Z"
    },
    {
      field: "status",
      before: null,
      after: "Pending"
    }
  ],
  reason: "Seeded demo data",
  channel: "System",
  assistantPrompt: null
},
  /** 68: Priya Shah cancelled Focus Pod 1 (seed 014), seeded: Meeting moved online. */
  podCancelled: {
  id: 68,
  at: "2026-09-27T15:00:00Z",
  actor: {
    id: "00000000-0000-4000-8000-100000000001",
    name: "Priya Shah"
  },
  onBehalfOf: null,
  action: "booking.cancelled",
  entityType: "Booking",
  entityId: "00000000-0000-4000-8000-400000000014",
  entityLabel: "Focus Pod 1",
  changes: [
    {
      field: "status",
      before: "Confirmed",
      after: "Cancelled"
    }
  ],
  reason: "Meeting moved online",
  channel: "System",
  assistantPrompt: null
},
  /** 1: the first seeded entry, Tue 22/09/2026 11:30Z, which is 12:30 in London (BST). */
  firstSeeded: {
  id: 1,
  at: "2026-09-22T11:30:00Z",
  actor: {
    id: "00000000-0000-4000-8000-100000000006",
    name: "Aisha Rahman"
  },
  onBehalfOf: null,
  action: "booking.created",
  entityType: "Booking",
  entityId: "00000000-0000-4000-8000-400000000007",
  entityLabel: "Thames",
  changes: [
    {
      field: "start",
      before: null,
      after: "2026-09-28T11:30:00Z"
    },
    {
      field: "end",
      before: null,
      after: "2026-09-28T13:30:00Z"
    },
    {
      field: "status",
      before: null,
      after: "Confirmed"
    }
  ],
  reason: "Seeded demo data",
  channel: "System",
  assistantPrompt: null
},
};
