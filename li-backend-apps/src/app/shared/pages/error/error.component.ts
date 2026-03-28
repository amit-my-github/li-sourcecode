import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-error',
  templateUrl: './error.component.html',
  styleUrls: ['./error.component.scss'],
})
export class ErrorComponent implements OnInit {
  errorCode!: number;
  errorMessage!: string;

  ngOnInit(): void {
    const storedData = localStorage.getItem('errorData');
    if (storedData) {
      const data = JSON.parse(storedData);
      this.errorCode = data.statusCode;
      this.errorMessage = data.message;
    }
  }
}
