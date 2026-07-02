import 'package:dio/dio.dart';

import '../../../core/api_client.dart';
import 'relation_option.dart';
import 'visitante.dart';

class VisitanteRepository {
  VisitanteRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<Visitante>> listar() async {
    final response = await _apiClient.dio.get<List<dynamic>>('/Visitante');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(Visitante.fromJson)
        .toList();
  }

  Future<Visitante> obter(int id) async {
    final response = await _apiClient.dio.get<Map<String, dynamic>>(
      '/Visitante/$id',
    );
    return Visitante.fromJson(response.data ?? {});
  }

  Future<void> cadastrar(Visitante visitante) async {
    await _apiClient.dio.post(
      '/Visitante/cadastrar',
      data: visitante.toPayload(),
    );
  }

  Future<void> atualizar(Visitante visitante) async {
    await _apiClient.dio.put(
      '/Visitante/atualizar/${visitante.id}',
      data: visitante.toPayload(),
    );
  }

  Future<List<RelationOption>> comunidades() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/Comunidade/selecionar',
    );
    return _options(response);
  }

  Future<List<RelationOption>> estruturas() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/EstruturasIgreja/selecionar',
    );
    return _options(response);
  }

  List<RelationOption> _options(Response<List<dynamic>> response) {
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(RelationOption.fromJson)
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }
}
