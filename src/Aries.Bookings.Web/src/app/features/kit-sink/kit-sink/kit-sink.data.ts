// Generated from docs/design/fixture/seed.json (seed rows 819, 774, 740, 770, 821, 818, 820, with 770 released as
// api-contract C8.6.1.4 puts it on the wire; the Room horizon and CON-4 window; the design now)
// and api-contract C2.8's clash-409 alternatives; the proposals from variants/proposal.json, assistant-confirmed.json,
// assistant-refused.json and assistant-change.json, their resources from seed.json; as the kit's API shapes. The /kit
// page's data only.
import type { Alternative, Booking, Proposal, ProposalRefusal, ResourceSummary } from '../../../kit';

const kewProposal = {
  id: '00000000-0000-4000-8000-800000000102',
  kind: 'CreateBooking',
  summary: 'Kew · 24/11/2026 14:00–15:00 · 6 people',
  resourceId: '00000000-0000-4000-8000-200000000003',
  start: '2026-11-24T14:00:00Z',
  end: '2026-11-24T15:00:00Z',
  attendees: 6,
  bookingId: null,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z'
} satisfies Proposal;

export const sinkData = {
  today: '2026-11-23',
  max: '2027-01-22',
  horizon: 60,
  opens: '08:00',
  closes: '19:00',
  cards: {
    upcoming: {
      id: '00000000-0000-4000-8000-400000000819',
      kind: 'Booking',
      status: 'Active',
      resource: {
        id: '00000000-0000-4000-8000-200000000004',
        name: 'Hampstead',
        type: 'Room',
        seats: 4,
        plate: null
      },
      start: '2026-11-25T09:00:00Z',
      end: '2026-11-25T10:00:00Z',
      attendees: 2,
      title: '1:1',
      catering: null,
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-23T09:13:00Z',
      checkedInAt: null,
      releasedAt: null
    },
    past: {
      id: '00000000-0000-4000-8000-400000000774',
      kind: 'Booking',
      status: 'Active',
      resource: {
        id: '00000000-0000-4000-8000-200000000003',
        name: 'Kew',
        type: 'Room',
        seats: 6,
        plate: null
      },
      start: '2026-11-20T17:30:00Z',
      end: '2026-11-20T18:30:00Z',
      attendees: 5,
      title: 'Interview',
      catering: null,
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-14T17:30:00Z',
      checkedInAt: null,
      releasedAt: null
    },
    cancelled: {
      id: '00000000-0000-4000-8000-400000000740',
      kind: 'Booking',
      status: 'Cancelled',
      resource: {
        id: '00000000-0000-4000-8000-200000000005',
        name: 'Focus Pod 1',
        type: 'Room',
        seats: 2,
        plate: null
      },
      start: '2026-11-18T09:15:00Z',
      end: '2026-11-18T11:15:00Z',
      attendees: 2,
      title: 'Retrospective',
      catering: null,
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      cancelledAt: '2026-11-17T23:15:00Z',
      cancelledBy: {
        id: '00000000-0000-4000-8000-100000000002',
        name: 'Sam Okafor'
      },
      cancelReason: 'Meeting moved online',
      createdAt: '2026-11-13T09:15:00Z',
      checkedInAt: null,
      releasedAt: null
    },
    released: {
      id: '00000000-0000-4000-8000-400000000770',
      kind: 'Booking',
      status: 'Cancelled',
      resource: {
        id: '00000000-0000-4000-8000-200000000002',
        name: 'Thames',
        type: 'Room',
        seats: 8,
        plate: null
      },
      start: '2026-11-20T10:15:00Z',
      end: '2026-11-20T12:15:00Z',
      attendees: 4,
      title: 'Sprint planning',
      catering: null,
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000003',
        name: 'Maya Chen'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000003',
        name: 'Maya Chen'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-14T10:15:00Z',
      checkedInAt: null,
      releasedAt: '2026-11-20T10:30:00Z'
    },
    pending: {
      id: '00000000-0000-4000-8000-400000000821',
      kind: 'Booking',
      status: 'Pending',
      resource: {
        id: '00000000-0000-4000-8000-200000000001',
        name: 'Board Room',
        type: 'Room',
        seats: 12,
        plate: null
      },
      start: '2026-11-26T14:00:00Z',
      end: '2026-11-26T16:00:00Z',
      attendees: 9,
      title: 'Design review',
      catering: null,
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000006',
        name: 'Aisha Rahman'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000006',
        name: 'Aisha Rahman'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-22T16:00:00Z',
      checkedInAt: null,
      releasedAt: null
    },
    block: {
      id: '00000000-0000-4000-8000-400000000818',
      kind: 'Block',
      status: 'Active',
      resource: {
        id: '00000000-0000-4000-8000-200000000003',
        name: 'Kew',
        type: 'Room',
        seats: 6,
        plate: null
      },
      start: '2026-11-30T08:00:00Z',
      end: '2026-12-02T19:00:00Z',
      attendees: null,
      title: null,
      catering: null,
      bookedFor: null,
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000001',
        name: 'Priya Shah'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-16T09:00:00Z',
      checkedInAt: null,
      releasedAt: null
    },
    catering: {
      id: '00000000-0000-4000-8000-400000000820',
      kind: 'Booking',
      status: 'Active',
      resource: {
        id: '00000000-0000-4000-8000-200000000001',
        name: 'Board Room',
        type: 'Room',
        seats: 12,
        plate: null
      },
      start: '2026-12-03T10:00:00Z',
      end: '2026-12-03T12:00:00Z',
      attendees: 10,
      title: 'Board meeting',
      catering: {
        itemId: '00000000-0000-4000-8000-300000000003',
        itemName: 'Sandwich platter',
        headcount: 10,
        notes: null,
        status: 'Active'
      },
      bookedFor: {
        id: '00000000-0000-4000-8000-100000000004',
        name: 'Jordan Lee'
      },
      bookedBy: {
        id: '00000000-0000-4000-8000-100000000001',
        name: 'Priya Shah'
      },
      cancelledAt: null,
      cancelledBy: null,
      cancelReason: null,
      createdAt: '2026-11-23T09:30:00Z',
      checkedInAt: null,
      releasedAt: null
    }
  },
  alternatives: {
    thames: {
      kind: 'SameResourceOtherTime',
      resourceId: '00000000-0000-4000-8000-200000000002',
      resourceName: 'Thames',
      start: '2026-11-24T13:00:00Z',
      end: '2026-11-24T14:00:00Z',
      seats: 8
    },
    kew: {
      kind: 'OtherResourceSameTime',
      resourceId: '00000000-0000-4000-8000-200000000003',
      resourceName: 'Kew',
      start: '2026-11-24T14:00:00Z',
      end: '2026-11-24T15:00:00Z',
      seats: 6
    }
  },
  attendees: 6,
  proposals: {
    kew: kewProposal,
    kewConfirmed: { ...kewProposal, bookingId: '00000000-0000-4000-8000-400000000901', status: 'Confirmed' },
    kewRejected: { ...kewProposal, status: 'Rejected' },
    poolCarFailed: {
      id: '00000000-0000-4000-8000-800000000106',
      kind: 'CreateBooking',
      summary: 'Pool Car 2 · 24/11/2026 09:00–13:00 · 2 people',
      resourceId: '00000000-0000-4000-8000-200000000008',
      start: '2026-11-24T09:00:00Z',
      end: '2026-11-24T13:00:00Z',
      attendees: 2,
      bookingId: null,
      status: 'Failed',
      expiresAt: '2026-11-23T10:10:00Z'
    },
    hampsteadChange: {
      id: '00000000-0000-4000-8000-800000000111',
      kind: 'ChangeBooking',
      summary: 'Hampstead · 25/11/2026 09:00–10:00 → 14:00–15:00 · 2 people',
      resourceId: '00000000-0000-4000-8000-200000000004',
      start: '2026-11-25T14:00:00Z',
      end: '2026-11-25T15:00:00Z',
      attendees: 2,
      bookingId: '00000000-0000-4000-8000-400000000819',
      status: 'Pending',
      expiresAt: '2026-11-23T10:10:00Z'
    }
  },
  proposalResources: {
    kew: { id: '00000000-0000-4000-8000-200000000003', name: 'Kew', type: 'Room', seats: 6, plate: null },
    poolCar2: { id: '00000000-0000-4000-8000-200000000008', name: 'Pool Car 2', type: 'Car', seats: 5, plate: 'AR24 BKB' },
    hampstead: { id: '00000000-0000-4000-8000-200000000004', name: 'Hampstead', type: 'Room', seats: 4, plate: null }
  },
  /** The signed violation state's words for variant assistant-refused's 422 (CON-6). */
  poolCarRefusal: { reason: 'Drivers only. 1 rule failed. Nothing was booked.', ruleIds: ['CON-6'] }
} satisfies {
  today: string; max: string; horizon: number; opens: string; closes: string; cards: Record<string, Booking>; alternatives: Record<string, Alternative>; attendees: number;
  proposals: Record<string, Proposal>; proposalResources: Record<string, ResourceSummary>; poolCarRefusal: ProposalRefusal;
};
