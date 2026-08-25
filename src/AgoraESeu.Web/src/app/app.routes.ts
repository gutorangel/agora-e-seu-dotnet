import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/home/home.component').then((m) => m.HomeComponent),
  },
  {
    path: 'compare',
    loadComponent: () =>
      import('./pages/compare/compare.component').then(
        (m) => m.CompareComponent
      ),
  },
  {
    path: 'search',
    loadComponent: () =>
      import('./pages/search/search.component').then(
        (m) => m.SearchComponent
      ),
  },
  {
    path: 'donations',
    loadComponent: () =>
      import('./pages/donations/donations.component').then(
        (m) => m.DonationsComponent
      ),
  },
  {
    path: 'messages',
    loadComponent: () =>
      import('./pages/messages/messages.component').then(
        (m) => m.MessagesComponent
      ),
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./pages/auth/login/login.component').then(
        (m) => m.LoginComponent
      ),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./pages/auth/register/register.component').then(
        (m) => m.RegisterComponent
      ),
  },
  {
    path: 'listings/new',
    loadComponent: () =>
      import('./pages/listings/create-listing/create-listing.component').then(
        (m) => m.CreateListingComponent
      ),
  },
  {
    path: 'listings/:id',
    loadComponent: () =>
      import('./pages/listings/listing-detail/listing-detail.component').then(
        (m) => m.ListingDetailComponent
      ),
  },
  { path: '**', redirectTo: '' },
];
