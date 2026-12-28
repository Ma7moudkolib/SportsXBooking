import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { CreateOrderResponse } from "../../models/payment/CreateOrderResponse";
import { CaptureResponse } from "../../models/payment/CaptureResponse";
import { Payment } from "../../models/payment/Payment";
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Payments`;

  getById(id: string): Observable<Payment | undefined> {
    return this.http.get<any>(`${this.apiUrl}/${id}`).pipe(map((p) => this.mapPayment(p)));
  }

  getByBookingId(bookingId: string): Observable<Payment | undefined> {
    return this.http.get<any>(`${this.apiUrl}/${bookingId}`).pipe(map((p) => this.mapPayment(p)));
  }

    createOrder(bookingId: number): Observable<CreateOrderResponse> {
      return this.http.post<CreateOrderResponse>(
        `${this.apiUrl}/bookings/${bookingId}/create-order`, {});
    }
  
    capture(orderId: string): Observable<CaptureResponse> {
      return this.http.post<CaptureResponse>(`${this.apiUrl}/capture`, { orderId });
    }
  payCash(bookingId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/bookings/${bookingId}/pay-cash`, {});
  }
  private mapPayment(p: any): Payment {
    return {
      id: String(p.paymentId),
      bookingId: String(p.bookingId),
      amount: p.amount,
      status: p.paymentStatus === 'Paid' ? 'Completed' : p.paymentStatus,
      transactionDate: new Date().toISOString()
    };
  }
}
