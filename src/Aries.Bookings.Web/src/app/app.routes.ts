import { inject } from '@angular/core';
import { RedirectFunction, Router, Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { roleGuard } from './core/auth/role.guard';
import { Activity } from './features/activity/activity/activity';
import { AdminBookings } from './features/bookings/admin-bookings/admin-bookings';
import { Book } from './features/bookings/book/book';
import { BookingDetail } from './features/bookings/booking/booking';
import { Find } from './features/bookings/find/find';
import { MyBookings } from './features/bookings/my-bookings/my-bookings';
import { KitSink } from './features/kit-sink/kit-sink/kit-sink';
import { NotFound } from './features/not-found/not-found/not-found';
import { AdminResource } from './features/resources/admin-resource/admin-resource';
import { AdminResources } from './features/resources/admin-resources/admin-resources';
import { Shell } from './shell/shell';
import { SignIn } from './features/sign-in/sign-in/sign-in';
import { AdminUsers } from './features/users/admin-users/admin-users';
import { AdminUtilisation } from './features/utilisation/admin-utilisation/admin-utilisation';

/** A redirect that carries the request's query to `path` (a plain `redirectTo` string drops it). */
const keepingQuery = (path: string): RedirectFunction => ({ queryParams }) => inject(Router).createUrlTree([path], { queryParams });

// web-architecture C5: /sign-in is public; every other route has authGuard; admin routes add roleGuard('Admin').
// `forbidden` is where roleGuard sends the wrong role: the not-found screen's forbidden state, naming the path.
// `/` goes to the home the sign-in page lands on (/find), so authGuard decides it like any other route.
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'find' },
  { path: 'sign-in', component: SignIn, title: 'Sign in · Aries bookings' },
  { path: 'kit', component: KitSink, title: 'Kit · Aries bookings' },
  // design-system C7: every other screen draws inside the app-shell, which holds the one main landmark.
  {
    path: '',
    component: Shell,
    children: [
      { path: 'find', component: Find, canActivate: [authGuard], title: 'Find · Aries bookings' },
      { path: 'book', component: Book, canActivate: [authGuard], title: 'Book · Aries bookings' },
      { path: 'bookings', component: MyBookings, canActivate: [authGuard], title: 'My bookings · Aries bookings' },
      { path: 'bookings/:id', component: BookingDetail, canActivate: [authGuard], title: 'Booking · Aries bookings' },
      { path: 'admin/users', component: AdminUsers, canActivate: [authGuard, roleGuard('Admin')], title: 'Users · Aries bookings' },
      { path: 'admin/resources', component: AdminResources, canActivate: [authGuard, roleGuard('Admin')], title: 'Resources · Aries bookings' },
      { path: 'admin/resources/:id', component: AdminResource, canActivate: [authGuard, roleGuard('Admin')], title: 'Resource · Aries bookings' },
      { path: 'admin/bookings', component: AdminBookings, canActivate: [authGuard, roleGuard('Admin')], title: 'All bookings · Aries bookings' },
      { path: 'admin/utilisation', component: AdminUtilisation, canActivate: [authGuard, roleGuard('Admin')], title: 'Utilisation · Aries bookings' },
      // AUDIT-2: Members reach their own activity; the API keeps them to it.
      { path: 'activity', component: Activity, canActivate: [authGuard], title: 'Activity · Aries bookings' },
      // AGENT-4 (assistant C7): the server names its UI routes `/search` and `/utilisation`; each opens the screen with the query.
      { path: 'search', redirectTo: keepingQuery('/find') },
      { path: 'utilisation', redirectTo: keepingQuery('/admin/utilisation') },
      { path: 'forbidden', component: NotFound, canActivate: [authGuard], data: { forbidden: true }, title: 'No access · Aries bookings' },
      { path: '**', component: NotFound, title: 'Not found · Aries bookings' },
    ],
  },
];
