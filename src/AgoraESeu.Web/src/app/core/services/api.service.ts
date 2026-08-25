import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // ─── Listings ─────────────────────────────────────────────
  getListings(params?: Record<string, string>): Observable<any> {
    let httpParams = new HttpParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value) httpParams = httpParams.set(key, value);
      });
    }
    return this.http.get(`${this.baseUrl}/listings`, { params: httpParams });
  }

  getListing(id: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/listings/${id}`);
  }

  createListing(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/listings`, data);
  }

  getCategories(): Observable<any> {
    return this.http.get(`${this.baseUrl}/listings/categories`);
  }

  // ─── Scraper / Compare ────────────────────────────────────
  searchPrices(query: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/scraper/search`, { params: { q: query } });
  }

  // ─── Donations ────────────────────────────────────────────
  getDonations(): Observable<any> {
    return this.http.get(`${this.baseUrl}/donations`);
  }

  createDonation(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/donations`, data);
  }

  requestDonation(id: string, message?: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/donations/${id}/request`, { message });
  }

  getMyDonationRequests(): Observable<any> {
    return this.http.get(`${this.baseUrl}/donations/my-requests`);
  }

  // ─── Messages ─────────────────────────────────────────────
  getConversations(): Observable<any> {
    return this.http.get(`${this.baseUrl}/messages/conversations`);
  }

  getConversation(listingId: string, userId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/messages/conversation/${listingId}/${userId}`);
  }

  sendMessage(data: { listingId: string; receiverId: string; content: string }): Observable<any> {
    return this.http.post(`${this.baseUrl}/messages`, data);
  }

  // ─── Questions ────────────────────────────────────────────
  getQuestions(listingId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/listings/${listingId}/questions`);
  }

  createQuestion(listingId: string, content: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/listings/${listingId}/questions`, { content });
  }
}
