import { Component, inject } from "@angular/core";
import { Router } from "@angular/router";

@Component({
    selector: 'app-header',
    templateUrl: './header.component.html',
    styleUrls: ['./header.component.css']
})
export default class HeaderComponent {
    private router = inject(Router);

    routeToHome(): void {
        this.router.navigate(['']);
    }
}