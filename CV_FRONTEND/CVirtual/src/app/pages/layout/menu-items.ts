import { MenuItem } from "primeng/api";

export const MENU: MenuItem[] = [
    {
        separator: true
    },
    {
        label: 'Administración',
        items: [
            {
                label: 'Usuarios',
                icon: 'pi pi-users',
                routerLink: ['/home/admin/usuarios']
            },
            {
                label: 'Clientes',
                icon: 'pi pi-building',
                routerLink: ['/home/admin/clientes']
            }
        ]
    },
    {
        label: 'Cuenta',
        items: [
            {
                label: 'Cerrar Sesión',
                icon: 'pi pi-sign-out'
            }
        ]
    }
];