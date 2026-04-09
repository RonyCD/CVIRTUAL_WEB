import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { AdminService, RegistrarUsuarioRequest } from '../../../core/services/admin.service';

@Component({
  selector: 'app-crear-usuario',
  templateUrl: './crear-usuario.component.html'
})
export class CrearUsuarioComponent {

  request: RegistrarUsuarioRequest = {
    idRol: 2,
    nombres: '',
    apPaterno: '',
    apMaterno: '',
    username: '',
    contrasenia: '',
    correo: '',
    ruc: '',
    telefono: '',
    celular1: '',
    celular2: '',
    nombreComercial: '',
    direccion: '',
    logo: ''
  };

  guardando = false;

  roles = [
    { label: 'Administrador', value: 1 },
    { label: 'Cliente', value: 2 }
  ];

  constructor(
    private adminService: AdminService,
    private router: Router,
    private messageService: MessageService
  ) {}

  guardar(): void {
    if (!this.request.nombres || !this.request.apPaterno || !this.request.username ||
        !this.request.contrasenia || !this.request.correo || !this.request.ruc ||
        !this.request.nombreComercial) {
      this.messageService.add({ severity: 'warn', summary: 'Atención', detail: 'Complete los campos obligatorios.' });
      return;
    }

    this.guardando = true;
    this.adminService.crearUsuario(this.request).subscribe({
      next: (res) => {
        this.guardando = false;
        if (res.success && res.data?.exito) {
          this.messageService.add({ severity: 'success', summary: 'Éxito', detail: 'Usuario creado correctamente.' });
          setTimeout(() => this.router.navigate(['/home/admin/usuarios']), 1500);
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.data?.mensaje || res.message });
        }
      },
      error: () => {
        this.guardando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Error al crear el usuario.' });
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/home/admin/usuarios']);
  }
}
