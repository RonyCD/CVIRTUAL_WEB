import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { AdminService, ObtenerUsuarioResponse } from '../../../core/services/admin.service';

@Component({
  selector: 'app-usuarios',
  templateUrl: './usuarios.component.html'
})
export class UsuariosComponent implements OnInit {

  usuarios: ObtenerUsuarioResponse[] = [];
  cargando = false;

  constructor(
    private adminService: AdminService,
    private router: Router,
    private messageService: MessageService,
    private confirmationService: ConfirmationService
  ) {}

  ngOnInit(): void {
    this.cargarUsuarios();
  }

  cargarUsuarios(): void {
    this.cargando = true;
    this.adminService.obtenerUsuarios().subscribe({
      next: (res) => {
        this.cargando = false;
        if (res.success) {
          this.usuarios = res.data;
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
        }
      },
      error: () => {
        this.cargando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'No se pudo cargar los usuarios.' });
      }
    });
  }

  irCrearUsuario(): void {
    this.router.navigate(['/home/admin/crear-usuario']);
  }

  irEditarUsuario(idUsuario: number): void {
    this.router.navigate(['/home/admin/editar-usuario', idUsuario]);
  }

  confirmarEliminar(usuario: ObtenerUsuarioResponse): void {
    this.confirmationService.confirm({
      message: `¿Está seguro de eliminar al usuario "${usuario.nombres} ${usuario.apPaterno}"?`,
      header: 'Confirmar eliminación',
      icon: 'pi pi-exclamation-triangle',
      accept: () => this.eliminarUsuario(usuario.idUsuario)
    });
  }

  private eliminarUsuario(idUsuario: number): void {
    this.adminService.eliminarUsuario(idUsuario).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.messageService.add({ severity: 'success', summary: 'Éxito', detail: 'Usuario eliminado correctamente.' });
          this.cargarUsuarios();
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message || 'No se pudo eliminar el usuario.' });
        }
      },
      error: () => {
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Error al eliminar el usuario.' });
      }
    });
  }
}
