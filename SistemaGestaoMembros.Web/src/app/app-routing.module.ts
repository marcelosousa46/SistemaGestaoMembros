import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { MembrosListComponent } from './features/membros/list/membros-list.component';
import { MembroFormComponent } from './features/membros/form/membro-form.component';
import { AuditComponent } from './features/audit/audit.component';

const routes: Routes = [
  {
    path: '',
    component: DashboardComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: 'registrar',
    component: RegisterComponent
  },
  {
    path: 'membros',
    component: MembrosListComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'membros/novo',
    component: MembroFormComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
  },
  {
    path: 'membros/editar/:id',
    component: MembroFormComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
  },
  {
    path: 'audit',
    component: AuditComponent,
    canActivate: [AuthGuard]
  },
  {
    path: '**',
    redirectTo: ''
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
