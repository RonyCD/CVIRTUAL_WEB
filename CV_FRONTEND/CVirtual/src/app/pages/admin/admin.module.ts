import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { AdminRoutingModule } from './admin-routing.module';
import { UsuariosComponent } from './usuarios/usuarios.component';
import { CrearUsuarioComponent } from './crear-usuario/crear-usuario.component';
import { EditarUsuarioComponent } from './editar-usuario/editar-usuario.component';
import { ClientesComponent } from './clientes/clientes.component';
import { EditarClienteComponent } from './editar-cliente/editar-cliente.component';

import { PrimengModule } from '../../core/material/primeng.module';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { DividerModule } from 'primeng/divider';

@NgModule({
  declarations: [
    UsuariosComponent,
    CrearUsuarioComponent,
    EditarUsuarioComponent,
    ClientesComponent,
    EditarClienteComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    AdminRoutingModule,
    PrimengModule,
    ConfirmDialogModule,
    ToastModule,
    DividerModule
  ],
  providers: [
    MessageService,
    ConfirmationService
  ]
})
export class AdminModule {}
