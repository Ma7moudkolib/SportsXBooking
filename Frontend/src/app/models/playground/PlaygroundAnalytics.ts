import { BookingsByMonth } from "../booking/BookingsByMonth";
import { PlaygroundPerformance } from "../playground/PlaygroundPerformance";


export interface PlaygroundAnalytics {
  totalBookings: number;
  confirmedBookings: number;
  pendingBookings: number;
  cancelledBookings: number;
  cancellationRate: number;
  totalRevenue: number;
  confirmedRevenue: number;
  playgroundStats: PlaygroundPerformance[];
  bookingsByMonth: BookingsByMonth[];
}
