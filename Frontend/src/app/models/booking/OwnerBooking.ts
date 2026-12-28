
export interface OwnerBooking {
  bookingId: number;
  playerId: number;
  customerName: string;
  customerEmail: string;
  playgroundId: number;
  playgroundName: string;
  bookingDate: string;
  startTime: string;
  endTime: string;
  totalPrice: number;
  status: string;
  createdAt: string;
}
