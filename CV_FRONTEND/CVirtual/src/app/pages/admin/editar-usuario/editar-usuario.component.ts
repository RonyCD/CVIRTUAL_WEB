import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { AdminService, EditarUsuarioRequest } from '../../../core/services/admin.service';

@Component({
  selector: 'app-editar-usuario',
  templateUrl: './editar-usuario.component.html'
})
export class EditarUsuarioComponent implements OnInit {

  request: EditarUsuarioRequest = {
    idUsuario: 0,
    idRol: 2,
    nombres: '',
    apPaterno: '',
    apMaterno: '',
    username: '',
    correo: ''
  };

  cargando = false;
  guardando = false;

  roles = [
    { label: 'Administrador', value: 1 },
    { label: 'Cliente', value: 2 }
  ];

  constructor(
    private adminService: AdminService,
    private route: ActivatedRoute,
    private router: Router,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id > 0) {
      this.cargarUsuario(id);
    }
  }

  cargarUsuario(idUsuario: number): void {
    this.cargando = true;
    this.adminService.obtenerUsuarioPorId(idUsuario).subscribe({
      next: (res) => {
        this.cargando = false;
        if (res.success && res.data) {
          const u = res.data;
          this.request = {
            idUsuario: u.idUsuario,
            idRol: u.idRol,
            nombres: u.nombres,
            apPaterno: u.apPaterno,
            apMaterno: u.apMaterno,
            username: u.username,
            correo: u.correo
          };
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
        }
      },
      error: () => {
        this.cargando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'No se pudo cargar el usuario.' });
      }
    });
  }

  guardar(): void {
    if (!this.request.nombres || !this.request.apPaterno || !this.request.username || !this.request.correo) {
      this.messageService.add({ severity: 'warn', summary: 'Atención', detail: 'Complete los campos obligatorios.' });
      return;
    }

    this.guardando = true;
    this.adminService.editarUsuario(this.request).subscribe({
      next: (res) => {
        this.guardando = false;
        if (res.success && res.data) {
          this.messageService.add({ severity: 'success', summary: 'Éxito', detail: 'Usuario actualizado correctamente.' });
          setTimeout(() => this.router.navigate(['/home/admin/usuarios']), 1500);
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message || 'No se pudo actualizar el usuario.' });
        }
      },
      error: () => {
        this.guardando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Error al actualizar el usuario.' });
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/home/admin/usuarios']);
  }
}
