// The kit's Angular components (design-system C8); features import the kit only from here.
export type {
  Alternative, Booking, BookingCatering, BookingKind, BookingStatus, Person, Proposal, ProposalKind, ProposalStatus, ResourceSummary,
} from './api-shapes';
export { AlternativeCard, type AlternativeState } from './alternative-card/alternative-card';
export { BookingCard } from './booking-card/booking-card';
export { DateField } from './date-field/date-field';
export { ProposalCard, type ProposalRefusal } from './proposal-card/proposal-card';
export { TimeField } from './time-field/time-field';
