import { Injectable } from '@angular/core';
import { CryptoService } from '../security/crypto.service';

@Injectable({
  providedIn: 'root',
})
export class LocalService {
  constructor(private cryptoService: CryptoService) {}

  saveEncryptData(key: string, value: string) {
    localStorage.setItem(key, this.cryptoService.encrypt(value));
  }

  saveData(key: string, value: string) {
    localStorage.setItem(key, value);
  }

  getDecryptedData(key: string) {
    let data = localStorage.getItem(key) ?? '';
    return this.cryptoService.decrypt(data);
  }

  getData(key: string) {
    return localStorage.getItem(key);
  }

  removeData(key: string) {
    localStorage.removeItem(key);
  }

  clearData() {
    localStorage.clear();
  }
}
