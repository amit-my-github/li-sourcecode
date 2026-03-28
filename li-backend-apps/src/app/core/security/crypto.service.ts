import { Injectable } from '@angular/core';
import * as CryptoJS from 'crypto-js';

@Injectable({
  providedIn: 'root',
})
export class CryptoService {
  riskLogicKeyTool = {
    vector: 'm0um6MPlrbp5aG8R',
    keySource: 'm0um6@MPlg#!dum6&^MP*lrbp',
  };
  private readonly iv = this.riskLogicKeyTool.vector;

  private key = CryptoJS.SHA256(this.riskLogicKeyTool.keySource)
    .toString()
    .substring(0, 31);

  encrypt(value: string): string {
    return CryptoJS.AES.encrypt(
      CryptoJS.enc.Utf8.parse(JSON.stringify(value)),
      CryptoJS.enc.Utf8.parse(this.key),
      {
        iv: CryptoJS.enc.Utf8.parse(this.iv),
        mode: CryptoJS.mode.CBC, // default
        padding: CryptoJS.pad.Pkcs7, // default
      }
    ).toString();
  }

  decrypt(txtToDecrypt: string) {
    if (!txtToDecrypt) {
      return null;
    }
    try {
      let decrypted = CryptoJS.AES.decrypt(
        txtToDecrypt,
        CryptoJS.enc.Utf8.parse(this.key),
        {
          iv: CryptoJS.enc.Utf8.parse(this.iv),
          mode: CryptoJS.mode.CBC,
          padding: CryptoJS.pad.Pkcs7,
        }
      ).toString(CryptoJS.enc.Utf8);
      if (decrypted) {
        return JSON.parse(decrypted);
      } else {
        return null;
      }
    } catch (error) {
      return null;
    }
  }
}
