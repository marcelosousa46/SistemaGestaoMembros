import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { MembrosListComponent } from './features/membros/list/membros-list.component';
import { MembroFormComponent } from './features/membros/form/membro-form.component';
import { AuditComponent } from './features/audit/audit.component';
import { MensalidadesListComponent } from './features/mensalidades/list/mensalidades-list.component';
import { PagarMensalidadeComponent } from './features/mensalidades/pagar/pagar-mensalidade.component';
import { CriarMensalidadeComponent } from './features/mensalidades/criar/criar-mensalidade.component';
import { PlanosListComponent } from './features/planos/list/planos-list.component';
import { PlanoFormComponent } from './features/planos/form/plano-form.component';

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
    path: 'mensalidades',
    component: MensalidadesListComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'mensalidades/nova',
    component: CriarMensalidadeComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
  },
  {
    path: 'mensalidades/pagar/:id',
    component: PagarMensalidadeComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
  },
  {
    path: 'planos',
    component: PlanosListComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'planos/novo',
    component: PlanoFormComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
  },
  {
    path: 'planos/editar/:id',
    component: PlanoFormComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Manager', 'Admin'] }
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
