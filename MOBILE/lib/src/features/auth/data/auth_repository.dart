import 'package:dio/dio.dart';

import '../../../core/api_client.dart';
import '../../../core/token_storage.dart';
import 'auth_session.dart';

class AuthRepository {
  AuthRepository(this._apiClient, this._tokenStorage);

  final ApiClient _apiClient;
  final TokenStorage _tokenStorage;

  Future<AuthSession?> restore() async {
    final token = await _tokenStorage.readToken();
    final refreshToken = await _tokenStorage.readRefreshToken();
    if (token == null || refreshToken == null) return null;

    return AuthSession(
      token: token,
      refreshToken: refreshToken,
      userId: '',
      userName: 'Sessao ativa',
      email: '',
      nomeCompleto: 'Utilizador IREUA',
      role: '',
    );
  }

  Future<AuthSession> login(String userNameOrEmail, String password) async {
    try {
      final response = await _apiClient.dio.post<Map<String, dynamic>>(
        '/Auth/login',
        data: {
          'userNameOrEmail': userNameOrEmail,
          'password': password,
        },
      );

      final session = AuthSession.fromJson(response.data ?? {});
      if (session.token.isEmpty) {
        throw Exception('A API nao retornou token de autenticacao.');
      }

      await _tokenStorage.saveTokens(
        token: session.token,
        refreshToken: session.refreshToken,
      );
      return session;
    } on DioException catch (error) {
      throw Exception(_apiError(error));
    }
  }

  Future<void> logout() => _tokenStorage.clear();

  String _apiError(DioException error) {
    final data = error.response?.data;
    if (data is Map<String, dynamic>) {
      if (data['mensagem'] != null) return data['mensagem'].toString();
      if (data['title'] != null) return data['title'].toString();
      final errors = data['errors'];
      if (errors is Map) {
        return errors.values
            .expand((value) => value is List ? value : [value])
            .join(' ');
      }
    }
    return error.message ?? 'Falha ao comunicar com a API.';
  }
}
