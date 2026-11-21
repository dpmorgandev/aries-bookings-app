using System.Text.Json.Serialization;

namespace Aries.Bookings.Api.Contracts;

/// <summary>A UI action the server derived from the tools that ran (assistant C7), typed by <c>type</c>.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(NavigateActionResponse), "navigate")]
[JsonDerivedType(typeof(HighlightSlotActionResponse), "highlightSlot")]
[JsonDerivedType(typeof(OpenBookingActionResponse), "openBooking")]
public abstract record UiActionResponse;
