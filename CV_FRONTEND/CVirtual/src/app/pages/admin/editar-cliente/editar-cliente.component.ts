import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { AdminService, EditarClienteRequest } from '../../../core/services/admin.service';

@Component({
  selector: 'app-editar-cliente',
  templateUrl: './editar-cliente.component.html'
})
export class EditarClienteComponent implements OnInit {

  request: EditarClienteRequest = {
    idCliente: 0,
    ruc: '',
    telefono: '',
    celular1: '',
    celular2: '',
    nombreComercial: '',
    direccion: '',
    logo: ''
  };

  cargando = false;
  guardando = false;

  constructor(
    private adminService: AdminService,
    private route: ActivatedRoute,
    private router: Router,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id > 0) {
      this.cargarCliente(id);
    }
  }

  cargarCliente(idCliente: number): void {
    this.cargando = true;
    this.adminService.obtenerClientePorId(idCliente).subscribe({
      next: (res) => {
        this.cargando = false;
        if (res.success && res.data) {
          const c = res.data;
          this.request = {
            idCliente: c.idCliente,
            ruc: c.ruc,
            telefono: c.telefono,
            celular1: c.celular1,
            celular2: c.celular2,
            nombreComercial: c.nombreComercial,
            direccion: c.direccion,
            logo: c.logo || ''
          };
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
        }
      },
      error: () => {
        this.cargando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'No se pudo cargar el cliente.' });
      }
    });
  }

  guardar(): void {
    if (!this.request.ruc || !this.request.nombreComercial) {
      this.messageService.add({ severity: 'warn', summary: 'Atención', detail: 'Complete los campos obligatorios.' });
      return;
    }

    this.guardando = true;
    this.adminService.editarCliente(this.request).subscribe({
      next: (res) => {
        this.guardando = false;
        if (res.success && res.data) {
          this.messageService.add({ severity: 'success', summary: 'Éxito', detail: 'Cliente actualizado correctamente.' });
          setTimeout(() => this.router.navigate(['/home/admin/clientes']), 1500);
        } else {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message || 'No se pudo actualizar el cliente.' });
        }
      },
      error: () => {
        this.guardando = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Error al actualizar el cliente.' });
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/home/admin/clientes']);
  }
}
