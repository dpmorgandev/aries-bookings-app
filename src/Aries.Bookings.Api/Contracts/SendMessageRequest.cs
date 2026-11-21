using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/assistant/conversations/{id}/messages</c> (assistant C6, C9): 1 to 1,000 characters.</summary>
public sealed record SendMessageRequest([Required, StringLength(1000, MinimumLength = 1)] string Text);
