import 'package:dio/dio.dart';

String apiErrorMessage(Object error) {
  if (error is DioException) {
    final data = error.response?.data;
    if (data is Map<String, dynamic>) {
      final mensagem = data['mensagem'];
      if (mensagem != null) return mensagem.toString();
      final title = data['title'];
      final errors = data['errors'];
      if (errors is Map) {
        final details = errors.values
            .expand((value) => value is List ? value : [value])
            .join(' ');
        if (details.trim().isNotEmpty) return details;
      }
      if (title != null) return title.toString();
    }
    return error.message ?? 'Falha ao comunicar com a API.';
  }
  return error.toString().replaceFirst('Exception: ', '');
}
