import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map, switchMap } from 'rxjs';
import { PlaygroundAnalytics } from "../../models/playground/PlaygroundAnalytics";
import { OwnerBookingFilters } from "../../models/booking/OwnerBookingFilters";
import { OwnerBooking } from "../../models/booking/OwnerBooking";
import { CreateBooking } from "../../models/booking/CreateBooking";
import { Booking } from "../../models/booking/Booking";
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Bookings`;

  private mapBooking = (b: any): Booking => {
    const bookingDate = String(b.bookingDate).split('T')[0];
    const startTime = `${bookingDate}T${b.startTime}`;
    const endTime = `${bookingDate}T${b.endTime}`;
    
    return {
      bookingId: String(b.bookingId),
      playgroundId: Number(b.playgroundId),
      playerId: String(b.playerId),
      startTime,
      endTime,
      status: b.status,
      totalPrice: b.totalPrice,
      playgroundName: `Playground #${b.playgroundId}`,
      expiresAt : String(b.expiresAt),
      bookingDate,
      createdAt : String(b.createdAt)
    };
  };

  getForUser(): Observable<Booking[]> {
    return this.http.get<any[]>(`${this.apiUrl}/player`).pipe(
      map(list => list.map(this.mapBooking))
    );
  }

  create(data: Omit<CreateBooking, 'id' | 'status'>): Observable<any> {
    const start = new Date(data.startTime);
    const end = new Date(data.endTime);
    const bookingDate = start.toISOString().split('T')[0];

    const payload = {
      playgroundId: Number(data.playgroundId),
      bookingDate,
      startTime: `${String(start.getUTCHours()).padStart(2, '0')}:${String(start.getUTCMinutes()).padStart(2, '0')}:00`,
      endTime: `${String(end.getUTCHours()).padStart(2, '0')}:${String(end.getUTCMinutes()).padStart(2, '0')}:00`
    };

    return this.http.post(this.apiUrl, payload);
  }

  cancel(id: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/cancel`, {});
  }

  getOwnerBookings(filters?: OwnerBookingFilters): Observable<OwnerBooking[]> {
    let params = new HttpParams();
    if (filters?.playgroundId) params = params.set('playgroundId', String(filters.playgroundId));
    if (filters?.status) params = params.set('status', filters.status);
    if (filters?.date) params = params.set('date', filters.date);
    return this.http.get<OwnerBooking[]>(`${this.apiUrl}/owner`, { params });
  }

  getOwnerBookingDetails(): Observable<OwnerBooking> {
    return this.http.get<OwnerBooking>(`${this.apiUrl}/owner`);
  }

  confirmBooking(id: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/confirm`, {});
  }

  getOwnerAnalytics(): Observable<PlaygroundAnalytics> {
    return this.http.get<PlaygroundAnalytics>(`${this.apiUrl}/owner/analytics`);
  }

  getById(id:number): Observable<Booking> {
    return this.http.get<Booking>(`${this.apiUrl}/${id}`);
  }
}
