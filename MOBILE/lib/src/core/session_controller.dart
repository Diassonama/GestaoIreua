import 'package:flutter/foundation.dart';

import '../features/auth/data/auth_repository.dart';
import '../features/auth/data/auth_session.dart';

class SessionController extends ChangeNotifier {
  SessionController(this._repository);

  final AuthRepository _repository;

  bool loading = true;
  AuthSession? session;

  bool get isAuthenticated => session != null;

  Future<void> restore() async {
    loading = true;
    notifyListeners();
    session = await _repository.restore();
    loading = false;
    notifyListeners();
  }

  Future<void> login(String userNameOrEmail, String password) async {
    session = await _repository.login(userNameOrEmail, password);
    notifyListeners();
  }

  Future<void> logout() async {
    await _repository.logout();
    session = null;
    notifyListeners();
  }
}
