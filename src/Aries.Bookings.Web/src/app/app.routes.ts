import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { roleGuard } from './core/auth/role.guard';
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
      { path: 'find', component: Find, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Find · Aries bookings' },
      { path: 'book', component: Book, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Book · Aries bookings' },
      { path: 'bookings', component: MyBookings, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'My bookings · Aries bookings' },
      { path: 'bookings/:id', component: BookingDetail, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Booking · Aries bookings' },
      { path: 'admin/users', component: AdminUsers, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Users · Aries bookings' },
      { path: 'admin/resources', component: AdminResources, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Resources · Aries bookings' },
      { path: 'admin/resources/:id', component: AdminResource, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Resource · Aries bookings' },
      { path: 'forbidden', component: NotFound, runGuardsAndResolvers: 'always', canActivate: [authGuard], data: { forbidden: true }, title: 'No access · Aries bookings' },
      { path: '**', component: NotFound, title: 'Not found · Aries bookings' },
    ],
  },
];
