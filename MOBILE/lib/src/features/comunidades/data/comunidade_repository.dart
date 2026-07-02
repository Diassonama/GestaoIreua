import '../../../core/api_client.dart';
import '../../visitantes/data/relation_option.dart';
import 'comunidade.dart';

class ComunidadeRepository {
  ComunidadeRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<Comunidade>> listar() async {
    final response = await _apiClient.dio.get<List<dynamic>>('/Comunidade');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(Comunidade.fromJson)
        .toList();
  }

  Future<void> cadastrar(Comunidade comunidade) async {
    await _apiClient.dio
        .post('/Comunidade/cadastrar', data: comunidade.toPayload());
  }

  Future<void> atualizar(Comunidade comunidade) async {
    await _apiClient.dio.put(
      '/Comunidade/atualizar/${comunidade.id}',
      data: comunidade.toPayload(),
    );
  }

  Future<List<RelationOption>> municipios() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/Municipio/selecionar');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map((json) => RelationOption.fromJson(json, useMunicipioName: true))
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }
}
