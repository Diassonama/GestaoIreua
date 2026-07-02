import '../../../core/api_client.dart';
import '../../visitantes/data/relation_option.dart';
import 'pessoa.dart';

class PessoaRepository {
  PessoaRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<Pessoa>> listar() async {
    final response = await _apiClient.dio.get<List<dynamic>>('/Pessoa');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(Pessoa.fromJson)
        .toList();
  }

  Future<void> cadastrar(Pessoa pessoa) async {
    await _apiClient.dio
        .post('/Pessoa/cadastrar-ministro', data: pessoa.toPayload());
  }

  Future<void> atualizar(Pessoa pessoa) async {
    await _apiClient.dio
        .put('/Pessoa/atualizar/${pessoa.id}', data: pessoa.toPayload());
  }

  Future<List<RelationOption>> comunidades() =>
      _getOptions('/Comunidade/selecionar');
  Future<List<RelationOption>> estruturas() =>
      _getOptions('/EstruturasIgreja/selecionar');
  Future<List<RelationOption>> municipios() =>
      _getOptions('/Municipio/selecionar', useMunicipioName: true);
  Future<List<RelationOption>> tiposPessoa() => _getOptions('/TipoPessoa');
  Future<List<RelationOption>> funcoes() => _getOptions('/Funco');
  Future<List<RelationOption>> generos() => _getOptions('/Genero');
  Future<List<RelationOption>> estadosCivis() => _getOptions('/EstadosCivi');
  Future<List<RelationOption>> formacoesAcademicas() =>
      _getOptions('/FormacaoAcademica');
  Future<List<RelationOption>> formacoesReligiosas() =>
      _getOptions('/FormacaoReligiosa');

  Future<List<RelationOption>> _getOptions(
    String endpoint, {
    bool useMunicipioName = false,
  }) async {
    final response = await _apiClient.dio.get<List<dynamic>>(endpoint);
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(
          (json) =>
              RelationOption.fromJson(json, useMunicipioName: useMunicipioName),
        )
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }
}
