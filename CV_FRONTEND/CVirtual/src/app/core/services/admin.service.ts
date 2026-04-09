import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface RegistrarUsuarioRequest {
  idRol: number;
  nombres: string;
  apPaterno: string;
  apMaterno: string;
  username: string;
  contrasenia: string;
  correo: string;
  ruc: string;
  telefono: string;
  celular1: string;
  celular2: string;
  nombreComercial: string;
  direccion: string;
  logo?: string;
}

export interface EditarUsuarioRequest {
  idUsuario: number;
  idRol: number;
  nombres: string;
  apPaterno: string;
  apMaterno: string;
  username: string;
  correo: string;
}

export interface EditarClienteRequest {
  idCliente: number;
  ruc: string;
  telefono: string;
  celular1: string;
  celular2: string;
  nombreComercial: string;
  direccion: string;
  logo?: string;
}

export interface ObtenerUsuarioResponse {
  idUsuario: number;
  idRol: number;
  nombres: string;
  apPaterno: string;
  apMaterno: string;
  username: string;
  correo: string;
}

export interface ObtenerClienteResponse {
  idCliente: number;
  idUsuario: number;
  ruc: string;
  telefono: string;
  celular1: string;
  celular2: string;
  nombreComercial: string;
  direccion: string;
  logo?: string;
}

export interface BaseResponse<T> {
  success: boolean;
  code: string;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  private readonly apiUrl = `${environment.apiUrl}/api/v1/admin`;

  constructor(private http: HttpClient) {}

  crearUsuario(request: RegistrarUsuarioRequest): Observable<BaseResponse<any>> {
    return this.http.post<BaseResponse<any>>(`${this.apiUrl}/crear-usuario`, request);
  }

  obtenerUsuarios(): Observable<BaseResponse<ObtenerUsuarioResponse[]>> {
    return this.http.get<BaseResponse<ObtenerUsuarioResponse[]>>(`${this.apiUrl}/obtener-usuarios`);
  }

  obtenerUsuarioPorId(idUsuario: number): Observable<BaseResponse<ObtenerUsuarioResponse>> {
    const params = new HttpParams().set('_IdUsuario', idUsuario);
    return this.http.get<BaseResponse<ObtenerUsuarioResponse>>(`${this.apiUrl}/obtener-usuario`, { params });
  }

  editarUsuario(request: EditarUsuarioRequest): Observable<BaseResponse<boolean>> {
    return this.http.put<BaseResponse<boolean>>(`${this.apiUrl}/editar-usuario`, request);
  }

  eliminarUsuario(idUsuario: number): Observable<BaseResponse<boolean>> {
    const params = new HttpParams().set('_IdUsuario', idUsuario);
    return this.http.delete<BaseResponse<boolean>>(`${this.apiUrl}/eliminar-usuario`, { params });
  }

  obtenerClientes(): Observable<BaseResponse<ObtenerClienteResponse[]>> {
    return this.http.get<BaseResponse<ObtenerClienteResponse[]>>(`${this.apiUrl}/obtener-clientes`);
  }

  obtenerClientePorId(idCliente: number): Observable<BaseResponse<ObtenerClienteResponse>> {
    const params = new HttpParams().set('_IdCliente', idCliente);
    return this.http.get<BaseResponse<ObtenerClienteResponse>>(`${this.apiUrl}/obtener-cliente`, { params });
  }

  editarCliente(request: EditarClienteRequest): Observable<BaseResponse<boolean>> {
    return this.http.put<BaseResponse<boolean>>(`${this.apiUrl}/editar-cliente`, request);
  }

  eliminarCliente(idCliente: number): Observable<BaseResponse<boolean>> {
    const params = new HttpParams().set('_IdCliente', idCliente);
    return this.http.delete<BaseResponse<boolean>>(`${this.apiUrl}/eliminar-cliente`, { params });
  }
}
