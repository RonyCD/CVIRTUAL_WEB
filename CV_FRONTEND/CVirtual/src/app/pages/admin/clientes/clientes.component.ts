import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { AdminService, ObtenerClienteResponse } from '../../../core/services/admin.service';

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.component.html'
})
export class ClientesComponent implements OnInit {

  clientes: ObtenerClienteResponse[] = [];
  cargando = false;

  constructor(
    private adminService: AdminService,
    private router: Router,
    private messageService: MessageService,
    private confirmationService: ConfirmationService
  ) {}

  ngOnInit(): void {
    this.cargarClientes();
  }

  cargarClientes(): void {
    this.cargando = true;
    this.adminService.obtenerClientes().subscribe({
      next: (res) => {
        this.cargando = false;
        if (res.success) {
          this.clientes = res.data;
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
        }
      },
      error: () => {
        this.cargando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'No se pudo cargar los clientes.' });
      }
    });
  }

  irEditarCliente(idCliente: number): void {
    this.router.navigate(['/home/admin/editar-cliente', idCliente]);
  }

  confirmarEliminar(cliente: ObtenerClienteResponse): void {
    this.confirmationService.confirm({
      message: `¿Está seguro de eliminar al cliente "${cliente.nombreComercial}"?`,
      header: 'Confirmar eliminación',
      icon: 'pi pi-exclamation-triangle',
      accept: () => this.eliminarCliente(cliente.idCliente)
    });
  }

  private eliminarCliente(idCliente: number): void {
    this.adminService.eliminarCliente(idCliente).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.messageService.add({ severity: 'success', summary: 'Éxito', detail: 'Cliente eliminado correctamente.' });
          this.cargarClientes();
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message || 'No se pudo eliminar el cliente.' });
        }
      },
      error: () => {
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Error al eliminar el cliente.' });
      }
    });
  }
}
