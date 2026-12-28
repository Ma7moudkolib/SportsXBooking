import {PaymentSummary} from '../payment/Payment';
 

export type BookingStatus =
  | 'Pending' | 'PendingApproval' | 'Confirmed'
  | 'Completed' | 'Cancelled' | 'Rejected' | 'Expired';



export interface Booking {
  bookingId: string;
  playerId: string;
  playgroundId: number;
  playgroundName?: string | null;
  playgroundImageUrl?: string | null;
  bookingDate: string;                 // "2026-02-01T00:00:00" (DateTime)
  startTime: string;                   // "08:00:00" (TimeSpan)
  endTime: string;                     // "09:00:00" (TimeSpan)
  totalPrice: number;
  status: BookingStatus;
  expiresAt: string | null;
  createdAt: string;                   // ISO datetime
  payment?: PaymentSummary | null;
}

// export interface Booking {
//   id: string;
//   playgroundId: string;
//   userId: string;
//   startTime: string;
//   endTime: string;
//   status: BookingStatus;
//   totalPrice: number;
//   playgroundName: string;
// }
