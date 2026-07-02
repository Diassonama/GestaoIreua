# IREUA Mobile

Aplicativo Flutter para o Sistema de Gestao IREUA.

## Requisitos

- Flutter SDK instalado.
- Android Studio ou Xcode para emuladores/build nativo.
- API backend IREUA acessivel pelo telemovel/emulador.

## Primeiro arranque

```bash
cd MOBILE
flutter pub get
flutter create --platforms=android,ios .
flutter run --dart-define=API_BASE_URL=http://localhost:5212/api
```

Para Android Emulator, se a API estiver no computador local:

```bash
flutter run --dart-define=API_BASE_URL=http://10.0.2.2:5212/api
```

Para telemovel fisico, use o IP da maquina na rede:

```bash
flutter run --dart-define=API_BASE_URL=http://192.168.1.10:5212/api
```

## MVP incluido

- Login com JWT.
- Persistencia segura do token.
- Home com dados do utilizador.
- Visitantes: listar, criar e editar.
