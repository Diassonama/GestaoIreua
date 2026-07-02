class AuthSession {
  const AuthSession({
    required this.token,
    required this.refreshToken,
    required this.userId,
    required this.userName,
    required this.email,
    required this.nomeCompleto,
    required this.role,
    this.profileId,
    this.comunidadeId,
    this.estruturaIgrejaId,
  });

  final String token;
  final String refreshToken;
  final String userId;
  final String userName;
  final String email;
  final String nomeCompleto;
  final String role;
  final int? profileId;
  final int? comunidadeId;
  final int? estruturaIgrejaId;

  factory AuthSession.fromJson(Map<String, dynamic> json) {
    return AuthSession(
      token: json['token'] as String? ?? '',
      refreshToken: json['refreshToken'] as String? ?? '',
      userId: json['userId']?.toString() ?? '',
      userName: json['userName'] as String? ?? '',
      email: json['email'] as String? ?? '',
      nomeCompleto: json['nomeCompleto'] as String? ?? '',
      role: json['role'] as String? ?? '',
      profileId: _intOrNull(json['profileId']),
      comunidadeId: _intOrNull(json['comunidadeId']),
      estruturaIgrejaId: _intOrNull(json['estruturaIgrejaId']),
    );
  }

  static int? _intOrNull(Object? value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }
}
