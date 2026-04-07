import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { BugDashboard } from './components/bug-dashboard/bug-dashboard';

const routes: Routes = [
  { path: '', component: BugDashboard },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
