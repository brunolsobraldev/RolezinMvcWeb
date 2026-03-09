CREATE DATABASE rolezinScript;
GO

USE rolezinScript;
GO

SET QUOTED_IDENTIFIER ON;
GO

CREATE SCHEMA auth; 
GO
CREATE SCHEMA social; 
GO
CREATE SCHEMA business; 
GO
CREATE SCHEMA commerce; 
GO
CREATE SCHEMA gamification;
GO
CREATE SCHEMA account; 
GO
CREATE SCHEMA operation; 
GO

-- tabela de Papel que podem ser atribuidos a usuarios para definir suas permissoes no sistema
CREATE TABLE auth.Papel (
	idPapel INT IDENTITY(1,1) NOT NULL
		CONSTRAINT PK_Papel PRIMARY KEY (idPapel),

	nomePapel VARCHAR(50) NOT NULL
		CONSTRAINT UQ_Papel_Nome UNIQUE (nomePapel),

	statusPapel TINYINT NOT NULL
		CONSTRAINT DF_Papel_statusPapel DEFAULT 1
		CHECK (statusPapel BETWEEN 0 AND 4)
);
GO

-- tabela de Permissao que podem ser associadas a Papel para definir o que pode ou nao fazer no sistema
CREATE TABLE auth.Permissao (
	idPermissao INT IDENTITY(1,1) NOT NULL
		CONSTRAINT PK_Permissao PRIMARY KEY (idPermissao),

	chavePermissao VARCHAR(50) NOT NULL
		CONSTRAINT UQ_Permissao_Chave UNIQUE (chavePermissao),

	descricaoPermissao VARCHAR(255) NOT NULL
);
GO

-- tabela composta para representar a relacao muitos-para-muitos entre Papel e Permissao, indicando quais permissoes estao associadas a cada papel
CREATE TABLE auth.PapelPermissao (
	idPapel INT NOT NULL
		CONSTRAINT FK_PapelPermissao_Papel 
			FOREIGN KEY (idPapel) REFERENCES auth.Papel(idPapel),

    idPermissao INT NOT NULL
		CONSTRAINT FK_PapelPermissao_Permissao FOREIGN KEY (idPermissao) 
			REFERENCES auth.Permissao(idPermissao),

    dataVinculo DATETIME2 NOT NULL
		CONSTRAINT DF_PapelPermissao_Data DEFAULT GETDATE(),

    CONSTRAINT PK_PapelPermissao PRIMARY KEY (idPapel, idPermissao) 
);
GO

-- tabela de Usuario que representa os usuarios do sistema, com informacoes de login e status
CREATE TABLE auth.Usuario (
	idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Usuario PRIMARY KEY (idUsuario),
	
	nickname VARCHAR(50) NOT NULL
		CONSTRAINT UQ_Usuario_Nickname UNIQUE (nickname),

	email VARCHAR(255) NOT NULL
		CONSTRAINT UQ_Usuario_Email UNIQUE (email),

	hashSenha VARCHAR(255) NOT NULL,
	verificado BIT NOT NULL
		CONSTRAINT DF_Usuario_Verificado DEFAULT 0,

	statusUsuario TINYINT NOT NULL
		CONSTRAINT DF_Usuario_statusUsuario DEFAULT 1
		CHECK (statusUsuario BETWEEN 0 AND 4),

	dataCriacao DATETIME2 NOT NULL
		CONSTRAINT DF_Usuario_Data DEFAULT GETDATE()
);
GO

CREATE INDEX IX_Usuario_Nickname ON auth.Usuario(nickname);
GO

-- tabela composta para representar a relacao muitos-para-muitos entre Usuario e Papel, indicando quais papeis estao associados a cada usuario
CREATE TABLE auth.UsuarioPapel (
	idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_UsuarioPapel_Usuario FOREIGN KEY (idUsuario) 
			REFERENCES auth.Usuario(idUsuario),

	idPapel INT NOT NULL
		CONSTRAINT FK_UsuarioPapel_Papel FOREIGN KEY (idPapel) 
			REFERENCES auth.Papel(idPapel),

	dataVinculo DATETIME2 
		CONSTRAINT DF_UsuarioPapel_Data DEFAULT GETDATE(),
	
	CONSTRAINT PK_UsuarioPapel PRIMARY KEY (idUsuario, idPapel) -- chave composta para garantir que cada usuario-papel seja unico
);
GO

-- tabela de Documento que representa os documentos pessoais dos usuarios, com informacoes como nome completo, cpf e data de nascimento
CREATE TABLE account.Documento (
	idDocumento UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Documento PRIMARY KEY (idDocumento),

	idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT UQ_Documento_Usuario UNIQUE (idUsuario), -- cada usuario pode ter apenas um documento associado 1:1
		CONSTRAINT FK_Documento_Usuario FOREIGN KEY (idUsuario) 
			REFERENCES auth.Usuario(idUsuario),

	nomeCompleto VARCHAR(255) NOT NULL,
	cpf CHAR(11) NOT NULL
		CONSTRAINT UQ_Documento_CPF UNIQUE (cpf),
		
	dataNascimento DATE NOT NULL,
	statusDocumento TINYINT 
		CONSTRAINT DF_Usuario_statusDocumento DEFAULT 1
		CHECK (statusDocumento BETWEEN 0 AND 4)
);
GO

-- tabela de Telefone que representa os numeros de telefone dos usuarios, com informacoes como ddi, ddd, numero e tipo do telefone
CREATE TABLE account.Telefone (
	idTelefone UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Telefone PRIMARY KEY (idTelefone),

	idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Telefone_Usuario FOREIGN KEY (idUsuario) 
			REFERENCES auth.Usuario(idUsuario),

	ddi CHAR(3) NOT NULL
		CONSTRAINT DF_Telefone_DDI DEFAULT '55',

	ddd CHAR(2) NULL,
	numero VARCHAR(15) NOT NULL,

	tipoTelefone TINYINT NOT NULL
		CONSTRAINT DF_Telefone_Tipo DEFAULT 1
		CHECK (tipoTelefone IN (1, 2, 3)), -- 1: Celular, 2: Residencial, 3: Comercial

	statusTelefone TINYINT NOT NULL
		CONSTRAINT DF_Telefone_statusTelefone DEFAULT 1
		CHECK (statusTelefone BETWEEN 0 AND 4),

	verificado BIT NOT NULL
        CONSTRAINT DF_Telefone_Verificado DEFAULT 0,

	CONSTRAINT UQ_Telefone_NumeroUnico UNIQUE (ddi, ddd, numero) -- garantir que cada numero de telefone seja unico no sistema
);
GO

CREATE UNIQUE INDEX UQ_Telefone_Ativo ON account.Telefone (ddi, ddd, numero) WHERE verificado = 1; -- índice filtrado para garantir que apenas números verificados sejam considerados únicos, permitindo que o mesmo número seja registrado por diferentes usuários enquanto não for verificado
CREATE INDEX IX_Telefone_Numero ON account.Telefone (ddd, numero);
CREATE INDEX IX_Telefone_idUsuario ON account.Telefone (idUsuario);
GO

-- tabela de TermoUso que representa os termos de uso do sistema, com informacoes sobre a versao, conteudo e data de publicacao dos termos
CREATE TABLE auth.TermoUso (
    idTermo INT IDENTITY(1,1)
		CONSTRAINT PK_TermoUso PRIMARY KEY (idTermo),

    versao VARCHAR(10) NOT NULL
		CONSTRAINT UQ_TermoUso_Versao UNIQUE (versao), -- garantir que cada versão dos termos de uso seja única

    conteudo NVARCHAR(MAX) NOT NULL
		CHECK (LEN(conteudo) > 0), -- garantir que o conteúdo dos termos de uso não seja vazio

    dataPublicacao DATETIME2
		CONSTRAINT DF_TermoUso_DataPublicacao DEFAULT GETDATE(),

    obrigatorio BIT
		CONSTRAINT DF_TermoUso_Obrigatorio DEFAULT 1
);
GO

-- tabela composta para representar a relacao muitos-para-muitos entre Usuario e TermoUso, indicando quais termos de uso cada usuario aceitou, com informacoes sobre a data do aceite e a origem do aceite
CREATE TABLE auth.TermoAceiteUsuario (
    idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_TermoAceiteUsuario_Usuario FOREIGN KEY (idUsuario)
			REFERENCES auth.Usuario(idUsuario),

    idTermo INT NOT NULL
		CONSTRAINT FK_TermoAceiteUsuario_TermoUso FOREIGN KEY (idTermo)
			REFERENCES auth.TermoUso(idTermo),

    dataAceite DATETIME2
		CONSTRAINT DF_TermoAceiteUsuario_Data DEFAULT GETDATE(),

    CONSTRAINT PK_TermoAceiteUsuario PRIMARY KEY (idUsuario, idTermo) -- chave composta para garantir que cada usuário-aceite seja único
);
GO

-- tabela de Perfil que representa o perfil do usuario, com informacoes adicionais como imagem, biografia e conquistas
CREATE TABLE account.Perfil (
	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Perfil PRIMARY KEY (idPerfil),

	idUsuario UNIQUEIDENTIFIER NOT NULL,
		CONSTRAINT UQ_Perfil_Usuario UNIQUE (idUsuario), -- cada usuario pode ter apenas um perfil associado 1:1
		CONSTRAINT FK_Perfil_Usuario FOREIGN KEY (idUsuario) 
			REFERENCES auth.Usuario(idUsuario),

	imagemPerfilUrl VARCHAR(255) NULL,
	biografia VARCHAR(500) NULL,
	quantidadeConquistas INT NOT NULL
		CONSTRAINT DF_Perfil_quantidadeConquistas DEFAULT 0,

	statusPerfil TINYINT NOT NULL
		CONSTRAINT DF_Perfil_statusPerfil DEFAULT 1,
		CHECK (statusPerfil BETWEEN 0 AND 4),
	
	tipoAssinatura TINYINT NOT NULL
		CONSTRAINT DF_Perfil_tipoAssinatura DEFAULT 1
);
GO

-- tabela de Log que registra as acoes realizadas pelos usuarios no sistema, com informacoes sobre o tipo de acao, data e descricao
CREATE TABLE auth.LoginUsuario (
	idLoginUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_LoginUsuario PRIMARY KEY (idLoginUsuario),

	idUsuario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_LoginUsuario_Usuario FOREIGN KEY (idUsuario) 
			REFERENCES auth.Usuario(idUsuario),

	tipoAcao VARCHAR(50) NOT NULL, -- tipo de acao realizada (ex: login e logout)
	dataAcao DATETIME2 
		CONSTRAINT DF_LoginUsuario_Data DEFAULT GETDATE(),

	descricaoAcao VARCHAR(255) NULL
);
GO

-- tabela de Conquista que representa as conquistas que os usuarios podem obter, com informacoes sobre o tipo, valor e status da conquista
CREATE TABLE gamification.Conquista (
	idConquista INT IDENTITY(1,1) NOT NULL
		CONSTRAINT PK_Conquista PRIMARY KEY (idConquista),

	nomeConquista VARCHAR(100) NOT NULL
		CONSTRAINT UQ_Conquista_Nome UNIQUE (nomeConquista),

	descricaoConquista VARCHAR(255) NOT NULL,
	imagemConquistaUrl VARCHAR(255) NULL,
	tipoConquista TINYINT NOT NULL
		CONSTRAINT DF_Conquista_Tipo DEFAULT 1
		CHECK (tipoConquista IN (1, 2, 3)), -- 1: Bronze, 2: Prata, 3: Ouro
	
	valorConquista INT NOT NULL, -- valor em pontos que a conquista concede ao usuario
	statusConquista TINYINT NOT NULL
		CONSTRAINT DF_Conquista_statusConquista DEFAULT 1,
		CHECK (statusConquista BETWEEN 0 AND 4)
);
GO

-- tabela composta para representar a relacao muitos-para-muitos entre Perfil e Conquista, indicando quais conquistas cada perfil possui
CREATE TABLE gamification.PerfilConquista (
	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_PerfilConquista_Perfil FOREIGN KEY (idPerfil) 
			REFERENCES account.Perfil(idPerfil),

	idConquista INT NOT NULL
		CONSTRAINT FK_PerfilConquista_Conquista FOREIGN KEY (idConquista) 
			REFERENCES gamification.Conquista(idConquista),

	dataConquista DATETIME2 
		CONSTRAINT DF_PerfilConquista_Data DEFAULT GETDATE(),
	
	CONSTRAINT PK_PerfilConquista PRIMARY KEY (idPerfil, idConquista) -- chave composta para garantir que cada perfil-conquista seja unico
);
GO

-- tabela para representar o progresso das conquistas de cada perfil, com informacoes sobre o progresso atual e a data de atualizacao
CREATE TABLE gamification.ConquistaProgresso (
	idConquista INT NOT NULL
		CONSTRAINT FK_ConquistaProgresso_Conquista FOREIGN KEY (idConquista) 
			REFERENCES gamification.Conquista(idConquista),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_ConquistaProgresso_Perfil FOREIGN KEY (idPerfil) 
			REFERENCES account.Perfil(idPerfil),

	progresso INT NOT NULL 
		CONSTRAINT DF_ConquistaProgresso_Valor DEFAULT 0,

	dataAtualizacao DATETIME2 
		CONSTRAINT DF_ConquistaProgresso_Data DEFAULT GETDATE(),
	
	CONSTRAINT PK_ConquistaProgresso PRIMARY KEY (idPerfil, idConquista) -- chave composta para garantir que cada perfil-conquista seja unico
);
GO

CREATE INDEX IX_ConquistaProgresso_Progresso ON gamification.ConquistaProgresso(progresso);
GO

-- tabela para representar o progresso geral do perfil, com informacoes sobre o progresso total e a data de atualizacao
CREATE TABLE gamification.PerfilProgresso (
	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_PerfilProgresso_Perfil FOREIGN KEY (idPerfil) 
			REFERENCES account.Perfil(idPerfil),

	progressoTotal INT NOT NULL
		CONSTRAINT DF_PerfilProgresso_Geral DEFAULT 0,

	progressoNivel INT NOT NULL
		CONSTRAINT DF_PerfilProgresso_Nivel DEFAULT 1,

	dataAtualizacao DATETIME2 
		CONSTRAINT DF_PerfilProgresso_Data DEFAULT GETDATE(),
	
	CONSTRAINT PK_PerfilProgresso PRIMARY KEY (idPerfil) -- chave primária para garantir que cada perfil tenha apenas um registro de progresso
);
GO

CREATE INDEX IX_PerfilProgresso_ProgressoGeral ON gamification.PerfilProgresso(progressoTotal);
GO

-- tabela de Cidade que representa as cidades onde os eventos podem ocorrer
CREATE TABLE business.Cidade (
	idCidade INT IDENTITY(1,1) NOT NULL
		CONSTRAINT PK_Cidade PRIMARY KEY (idCidade),

	cidade VARCHAR(100) NOT NULL,
	estado CHAR(2) NOT NULL
		CONSTRAINT UQ_Cidade_Estado UNIQUE (cidade, estado)
);
GO

CREATE INDEX IX_Cidade_Estado ON business.Cidade(cidade, estado);
GO

-- tabela de Categoria que representa as categorias de estabelecimentos, com informacoes como nome e status
CREATE TABLE business.Categoria (
	idCategoria UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Categoria PRIMARY KEY (idCategoria),

	nomeCategoria NVARCHAR(100) NOT NULL
		CONSTRAINT UQ_Categoria_Nome UNIQUE (nomeCategoria),

	statusCategoria TINYINT NOT NULL
		CONSTRAINT DF_Categoria_statusCategoria DEFAULT 1
		CHECK (statusCategoria BETWEEN 0 AND 4)	
);
GO

CREATE INDEX IX_Categoria_Nome ON business.Categoria(nomeCategoria);
GO

-- tabela de Estabelecimento que representa os estabelecimentos associados aos usuarios, com informacoes como nome, endereco e categoria
CREATE TABLE business.Estabelecimento (
	idEstabelecimento UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Estabelecimento PRIMARY KEY (idEstabelecimento),

	idCategoria UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Estabelecimento_Categoria FOREIGN KEY (idCategoria) 
			REFERENCES business.Categoria(idCategoria),

	idCidade INT NOT NULL
		CONSTRAINT FK_Estabelecimento_Cidade FOREIGN KEY (idCidade) 
			REFERENCES business.Cidade(idCidade),

	idEstabelecimentoSucessor UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Estabelecimento_EstabelecimentoSucessor FOREIGN KEY (idEstabelecimentoSucessor) 
			REFERENCES business.Estabelecimento(idEstabelecimento),

	nomeEstabelecimento VARCHAR(255) NOT NULL,
	osmId BIGINT NOT NULL
		CONSTRAINT UQ_Estabelecimento_OsmId UNIQUE (osmId),

	--posicao GEOGRAPHY NOT NULL, 

	mediaAvaliacao DECIMAL(3,2) NOT NULL
		CONSTRAINT DF_Estabelecimento_Avaliacao DEFAULT 0.0,

	verificacao BIT NOT NULL
		CONSTRAINT DF_Estabelecimento_Verificacao DEFAULT 0,

	statusEstabelecimento TINYINT NOT NULL
		CONSTRAINT DF_Estabelecimento_statusEstabelecimento DEFAULT 1
		CHECK (statusEstabelecimento BETWEEN 0 AND 4),

	faixaPreco DECIMAL(3,2) NOT NULL,
	tipoAssinatura TINYINT NOT NULL
		CONSTRAINT DF_Estabelecimento_tipoAssinatura DEFAULT 0
);
GO

CREATE INDEX IX_Estabelecimento_Categoria ON business.Estabelecimento(idCategoria);
CREATE INDEX IX_Estabelecimento_Nome ON business.Estabelecimento(nomeEstabelecimento);
GO

--
CREATE TABLE business.EstabelecimentoDono (
	idUsuario UNIQUEIDENTIFIER
		CONSTRAINT FK_EstabelecimentoDono_Usuario FOREIGN KEY (idUsuario)
			REFERENCES auth.Usuario(idUsuario),

	idEstabelecimento UNIQUEIDENTIFIER
		CONSTRAINT FK_EstabelecimentoDono_Estabelecimento FOREIGN KEY (idEstabelecimento)
			REFERENCES business.Estabelecimento(idEstabelecimento),

	CONSTRAINT PK_EstabelecimentoDono PRIMARY KEY (idUsuario, idEstabelecimento),
		
	documentoComprobatorioUrl VARCHAR(255) NOT NULL,
	dataVinculo DATETIME2 
		CONSTRAINT DF_EstabelecimentoDono_dataVinculo DEFAULT GETDATE(),
	
	statusVinculo TINYINT NOT NULL
		CONSTRAINT DF_EstabelecimentoDono_statusVinculo DEFAULT 1
);
GO

-- tabela de HorarioFuncionamento que representa os horarios de funcionamento dos estabelecimentos, com informacoes sobre o dia da semana e horario de abertura e fechamento
CREATE TABLE business.HorarioFuncionamento (
	idHorario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_HorarioFuncionamento PRIMARY KEY (idHorario),

	idEstabelecimento UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_HorarioFuncionamento_Estabelecimento FOREIGN KEY (idEstabelecimento) 
			REFERENCES business.Estabelecimento(idEstabelecimento),

	diaSemana TINYINT NOT NULL
		CHECK (diaSemana BETWEEN 1 AND 7), -- 1: Domingo, 2: Segunda-feira, ..., 7: Sábado

	horaAbertura TIME NOT NULL,
	horaFechamento TIME NOT NULL
);
GO

CREATE INDEX IX_HorarioFuncionamento_Estabelecimento ON business.HorarioFuncionamento(idEstabelecimento);
GO

-- tabela de Publicacao que representa as publicacoes feitas pelos usuarios, com informacoes sobre a data, quantidade de curtidas e status da publicacao
CREATE TABLE social.Publicacao (
	idPublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Publicacao PRIMARY KEY (idPublicacao),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Publicacao_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	dataPublicacao DATETIME2 
		CONSTRAINT DF_Publicacao_Data DEFAULT GETDATE(),

	quantidadeCurtidas INT NOT NULL
		CONSTRAINT DF_Publicacao_Curtidas DEFAULT 0,

	statusPublicacao TINYINT NOT NULL
		CONSTRAINT DF_Publicacao_statusPublicacao DEFAULT 1
		CHECK (statusPublicacao BETWEEN 0 AND 4),
	
	privada BIT NOT NULL -- indica se a publicação é pública (0) ou privada (1)
		CONSTRAINT DF_Publicacao_Private DEFAULT 0
);
GO

CREATE INDEX IX_Publicacao_Perfil ON social.Publicacao(idPerfil);
GO

-- tabela de Evento fixos ou variados que representa os eventos criados pelos usuarios
CREATE TABLE business.Evento (
	idEvento UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Evento PRIMARY KEY (idEvento),

	idEstabelecimento UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Evento_Estabelecimento 
			FOREIGN KEY (idEstabelecimento) REFERENCES business.Estabelecimento(idEstabelecimento),

	idPerfilCriador UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Evento_Perfil 
			FOREIGN KEY (idPerfilCriador) REFERENCES account.Perfil(idPerfil),

	idCategoria UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Evento_Categoria 
			FOREIGN KEY (idCategoria) REFERENCES business.Categoria(idCategoria),

	idCidade INT NOT NULL
		CONSTRAINT FK_Evento_Cidade 
			FOREIGN KEY (idCidade) REFERENCES business.Cidade(idCidade),

	nome NVARCHAR(150) NOT NULL,
	descricao NVARCHAR(1000) NULL,
	dataInicio DATETIME2 NOT NULL,
	dataFim DATETIME2 NOT NULL,
	mediaAvaliacao DECIMAL (3,2)
		CONSTRAINT DF_Evento_mediaAvaliacao DEFAULT 0.00,

	quantidadeAvaliacao BIGINT NOT NULL
		CONSTRAINT DF_Evento_quantidadeAvaliacao DEFAULT 0,

	recorente BIT NOT NULL
		CONSTRAINT DF_Evento_recorente DEFAULT 0,

	statusEvento TINYINT
		CONSTRAINT DF_Evento_statusEvento DEFAULT 1,

	verificacao VARCHAR(30)
		CONSTRAINT DF_Evento_verificacao DEFAULT 'Pendente'
);
GO

-- tabela de RolePublicacao que representa os item geral da publicacao, com informacoes sobre o titulo, descricao e status
CREATE TABLE social.RolePublicacao (
	idRolePublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_RolePublicacao PRIMARY KEY (idRolePublicacao),

	idPublicacao UNIQUEIDENTIFIER NOT NULL
	CONSTRAINT FK_RolePublicacao_Publicacao 
			FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

	titulo VARCHAR(255) NOT NULL,
	descricao VARCHAR(500) NOT NULL,
	statusRolePublicacao TINYINT NOT NULL
		CONSTRAINT DF_RolePublicacao_statusRolePublicacao DEFAULT 1
		CHECK (statusRolePublicacao BETWEEN 0 AND 4),

	CONSTRAINT UQ_RolePublicacao_Publicacao UNIQUE (idPublicacao) -- garantir que cada publicacao tenha apenas um role associado 1:1
);
GO

CREATE INDEX IX_RolePublicacao_Publicacao ON social.RolePublicacao(idPublicacao);
GO 

-- tabela de RoleItem que representa os itens de um role, com informacoes sobre o estabelecimento associado, titulo, descricao, ordenacao e avaliacao do item
CREATE TABLE dbo.RoleItem (
	idRoleItem UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_RoleItem PRIMARY KEY (idRoleItem),

	idRolePublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_RoleItem_RolePublicacao 
			FOREIGN KEY (idRolePublicacao) REFERENCES social.RolePublicacao(idRolePublicacao),

	idEstabelecimento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_RoleItem_Estabelecimento 
			FOREIGN KEY (idEstabelecimento) REFERENCES business.Estabelecimento(idEstabelecimento),

	idEvento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_RoleItem_Evento
			FOREIGN KEY (idEvento) REFERENCES business.Evento(idEvento),

	CHECK ((idEstabelecimento IS NOT NULL AND idEvento IS NULL) OR (idEstabelecimento IS NULL AND idEvento IS NOT NULL)), -- garantir que o item esteja associado a um estabelecimento ou evento, mas não ambos

	titulo NVARCHAR(255) NOT NULL,
	descricao NVARCHAR(500) NOT NULL,

	ordenacao INT NOT NULL
		CONSTRAINT DF_RoleItem_Ordenacao DEFAULT 0,

	avaliacao DECIMAL(3,2) NOT NULL
		CONSTRAINT DF_RoleItem_Avaliacao DEFAULT 0.00,
			
	dataVisita DATETIME2 
		CONSTRAINT DF_RoleItem_Data DEFAULT GETDATE(),

	statusRoleItem TINYINT NOT NULL
		CONSTRAINT DF_RoleItem_statusRoleItem DEFAULT 1
		CHECK (statusRoleItem BETWEEN 0 AND 4),

	CONSTRAINT UQ_RoleItem_Ordenacao UNIQUE (idRolePublicacao, ordenacao) -- garantir que a ordenação seja única dentro de cada rolePublicação
);
GO

CREATE INDEX IX_RoleItem_RolePublicacao ON dbo.RoleItem(idRolePublicacao);
CREATE INDEX IX_RoleItem_Estabelecimento ON dbo.RoleItem(idEstabelecimento);
CREATE INDEX IX_RoleItem_Ordenacao ON dbo.RoleItem(idRolePublicacao, ordenacao);
GO

-- 
CREATE TABLE social.RoleItemDetalhe (
	idRoleItem UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_RoleItemDetalhe PRIMARY KEY (idRoleItem),
		CONSTRAINT FK_RoleItemDetalhe_idRoleItem FOREIGN KEY (idRoleItem)
			REFERENCES dbo.RoleItem(idRoleItem),

	descricao NVARCHAR(2000) NULL,
	valorGasto DECIMAL(10,2) NULL,
	nivelLotacao TINYINT NULL,
	foiGratuito BIT NULL
		CONSTRAINT DF_RoleItemDetalhe_foiGratuito DEFAULT 0
);
GO

-- tabela de CurtidaPublicacao que representa as curtidas feitas pelos usuarios nas publicacoes, com informacoes sobre o perfil que curtiu, a publicacao curtida e a data da curtida
CREATE TABLE social.CurtidaPublicacao (
	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Curtida_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	idPublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Curtida_Publicacao 
			FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

	dataCurtida DATETIME2 
		CONSTRAINT DF_Curtida_Data DEFAULT GETDATE(),

	CONSTRAINT UQ_Curtida_PerfilPublicacao UNIQUE (idPerfil, idPublicacao) -- garantir que cada perfil possa curtir uma publicação apenas uma vez
);
GO

-- tabela de Comentario que representa os comentarios feitos pelos usuarios nas publicacoes, com informacoes sobre o comentario, quantidade de curtidas e status do comentario
CREATE TABLE social.Comentario (
	idComentario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Comentario PRIMARY KEY (idComentario),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Comentario_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	idPublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Comentario_Publicacao 
			FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

	idComentarioPai UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Comentario_Pai 
			FOREIGN KEY (idComentarioPai) REFERENCES social.Comentario(idComentario),

	comentario NVARCHAR(1000) NOT NULL,

	dataComentario DATETIME2
		CONSTRAINT DF_Comentario_Data DEFAULT GETDATE(),

	statusComentario TINYINT NOT NULL
		CONSTRAINT DF_Comentario_statusComentario DEFAULT 1
		CHECK (statusComentario BETWEEN 0 AND 4)
);
GO

CREATE INDEX IX_Comentario_Perfil ON social.Comentario(idPerfil);
CREATE INDEX IX_Comentario_Publicacao ON social.Comentario(idPublicacao);
GO

-- tabela de CurtidaComentario que representa as curtidas feitas pelos usuarios nos comentarios, com informacoes sobre o perfil que curtiu, o comentario curtido e a data da curtida
CREATE TABLE social.CurtidaComentario (
	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_CurtidaComentario_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	idComentario UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_CurtidaComentario_Comentario 
			FOREIGN KEY (idComentario) REFERENCES social.Comentario(idComentario),

	dataCurtida DATETIME2 
		CONSTRAINT DF_CurtidaComentario_Data DEFAULT GETDATE(),

	CONSTRAINT UQ_CurtidaComentario_PerfilComentario UNIQUE (idPerfil, idComentario) -- garantir que cada perfil possa curtir um comentário apenas uma vez
);
GO

-- tabela de Relacionamento que representa os relacionamentos de seguimento entre perfis, com informacoes sobre o perfil seguidor, o perfil seguido e a data do seguimento
CREATE TABLE account.Relacionamento (
	idSeguidor UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Relacionamento_Seguidor 
			FOREIGN KEY (idSeguidor) REFERENCES account.Perfil(idPerfil),

	idSeguido UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Relacionamento_Seguido 
			FOREIGN KEY (idSeguido) REFERENCES account.Perfil(idPerfil),

	dataCriacao DATETIME2 
		CONSTRAINT DF_Relacionamento_Data DEFAULT GETDATE(),

	CONSTRAINT PK_Relacionamento PRIMARY KEY (idSeguidor, idSeguido) -- chave composta para garantir que cada relacionamento seja único
);
GO

CREATE INDEX IX_Relacionamento_Seguido ON account.Relacionamento(idSeguido, idSeguidor);
GO

-- tabela de Bloqueio que representa os bloqueios entre perfis, com informacoes sobre o perfil que bloqueou, o perfil bloqueado e a data do bloqueio
CREATE TABLE account.Bloqueio (
	idBloqueador UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Bloqueio_Bloqueador
			FOREIGN KEY (idBloqueador) REFERENCES account.Perfil(idPerfil),
				
	idBloqueado UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Bloqueio_Bloqueado
			FOREIGN KEY (idBloqueado) REFERENCES account.Perfil(idPerfil),

	dataCriacao DATETIME2 
		CONSTRAINT DF_Bloqueio_Data DEFAULT GETDATE(),

	CONSTRAINT PK_Bloqueio PRIMARY KEY (idBloqueador, idBloqueado) -- chave composta para garantir que cada bloqueio seja único
);
GO

-- tabela de Silenciamento que representa os silenciamentos entre perfis, com informacoes sobre o perfil que silenciou, o perfil silenciado e a data do silenciamento
CREATE TABLE account.Silenciamento (
	idSilenciador UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Silenciamento_Silenciador 
			FOREIGN KEY (idSilenciador) REFERENCES account.Perfil(idPerfil),

	idSilenciado UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Silenciamento_Silenciado 
			FOREIGN KEY (idSilenciado) REFERENCES account.Perfil(idPerfil),

	dataCriacao DATETIME2 
		CONSTRAINT DF_Silenciamento_Data DEFAULT GETDATE(),

	CONSTRAINT PK_Silenciamento PRIMARY KEY (idSilenciador, idSilenciado) -- chave composta para garantir que cada silenciamento seja único
);
GO

-- tabela de Denuncia que representa as denuncias feitas pelos usuarios, com informacoes sobre o denunciante, o denunciado, o motivo e o status da denuncia
CREATE TABLE operation.Denuncia (
    idDenuncia UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_Denuncia PRIMARY KEY (idDenuncia),

    idDenunciante UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT FK_Denuncia_Denunciante 
            FOREIGN KEY (idDenunciante) REFERENCES account.Perfil(idPerfil),

    -- Arcos de Denúncia (O que está sendo denunciado?)
    idDenunciado UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_Denuncia_PerfilAlvo 
            FOREIGN KEY (idDenunciado) REFERENCES account.Perfil(idPerfil),

    idPublicacao UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_Denuncia_Publicacao 
            FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

    idEvento UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_Denuncia_Evento 
            FOREIGN KEY (idEvento) REFERENCES business.Evento(idEvento),

    idComentario UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_Denuncia_Comentario 
            FOREIGN KEY (idComentario) REFERENCES social.Comentario(idComentario),

    motivo VARCHAR(255) NOT NULL,
    descricaoDenuncia NVARCHAR(1000) NULL,
    dataDenuncia DATETIME2 
		CONSTRAINT DF_Denuncia_Data DEFAULT GETDATE(),
    
    statusDenuncia TINYINT NOT NULL
        CONSTRAINT DF_Denuncia_statusDenuncia DEFAULT 1
        CHECK (statusDenuncia BETWEEN 0 AND 4), -- 1: Pendente, 2: Em Analise, 3: Resolvida, 4: Rejeitada

    -- A Trava de Segurança: impede denúncia sem alvo ou com alvos múltiplos
    CONSTRAINT CK_Denuncia_AlvoUnico CHECK (
        (idDenunciado IS NOT NULL AND idPublicacao IS NULL AND idEvento IS NULL AND idComentario IS NULL) OR
        (idDenunciado IS NULL AND idPublicacao IS NOT NULL AND idEvento IS NULL AND idComentario IS NULL) OR
        (idDenunciado IS NULL AND idPublicacao IS NULL AND idEvento IS NOT NULL AND idComentario IS NULL) OR
        (idDenunciado IS NULL AND idPublicacao IS NULL AND idEvento IS NULL AND idComentario IS NOT NULL)
    )
);
GO

CREATE INDEX IX_Denuncia_Denunciante ON operation.Denuncia(idDenunciante);
CREATE INDEX IX_Denuncia_Denunciado ON operation.Denuncia(idDenunciado);
GO

-- tabela de Hashtag que representa as hashtags que podem ser associadas às publicações, com informações sobre o nome e status da hashtag
CREATE TABLE social.Hashtag (
	idHashtag INT IDENTITY(1,1) NOT NULL
		CONSTRAINT PK_Hashtag PRIMARY KEY (idHashtag),

	nomeHashtag VARCHAR(100) NOT NULL
		CONSTRAINT UQ_Hashtag_Nome UNIQUE (nomeHashtag),

	statusHashtag TINYINT NOT NULL
		CONSTRAINT DF_Hashtag_statusHashtag DEFAULT 1
		CHECK (statusHashtag BETWEEN 0 AND 4)
);
GO

CREATE INDEX IX_Hashtag_Nome ON social.Hashtag(nomeHashtag);
GO

-- tabela de PublicacaoHashtag que representa a relacao muitos-para-muitos entre Publicacao e Hashtag, indicando quais hashtags estão associadas a cada publicação
CREATE TABLE social.PublicacaoHashtag (
	idPublicacao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_PublicacaoHashtag_Publicacao 
			FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

	idHashtag INT NOT NULL
		CONSTRAINT FK_PublicacaoHashtag_Hashtag 
			FOREIGN KEY (idHashtag) REFERENCES social.Hashtag(idHashtag),

	dataVinculo DATETIME2 
		CONSTRAINT DF_PublicacaoHashtag_Data DEFAULT GETDATE(),
	
	CONSTRAINT PK_PublicacaoHashtag PRIMARY KEY (idPublicacao, idHashtag) -- chave composta para garantir que cada publicação-hashtag seja única
);
GO

CREATE INDEX IX_PublicacaoHashtag_Publicacao ON social.PublicacaoHashtag(idPublicacao);
CREATE INDEX IX_PublicacaoHashtag_Hashtag ON social.PublicacaoHashtag(idHashtag);
GO

-- 
CREATE TABLE social.PublicacaoEstatistica (
    idPublicacao UNIQUEIDENTIFIER NOT NULL,
		CONSTRAINT FK_Estatistica_Publicacao FOREIGN KEY (idPublicacao) 
			REFERENCES social.Publicacao(idPublicacao) 
			ON DELETE CASCADE,

    quantidadeCurtidas BIGINT
		CONSTRAINT DF_quantidadeCurtidas DEFAULT 0,

    quantidadeComentarios BIGINT
		CONSTRAINT DF_quantidadeComentarios DEFAULT 0
);
GO

-- tabela de InteressePerfil que representa os interesses declarados ou inferidos dos perfis, com informacoes sobre a hashtag de interesse, a origem do interesse e o status do interesse
CREATE TABLE social.InteressePerfil (
	idHashtag INT NOT NULL
		CONSTRAINT FK_InteressePerfil_Hashtag 
			FOREIGN KEY (idHashtag) REFERENCES social.Hashtag(idHashtag),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_InteressePerfil_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	origem TINYINT NOT NULL
		CONSTRAINT DF_InteressePerfil_Origem DEFAULT 1
		CHECK (origem IN (1, 2)), -- 1: Interesse declarado pelo usuário, 2: Interesse inferido pelo sistema com base nas interações do usuário

	dataVinculo DATETIME2 CONSTRAINT DF_InteressePerfil_Data DEFAULT GETDATE(),
	statusInteresse TINYINT NOT NULL
		CONSTRAINT DF_InteressePerfil_statusInteresse DEFAULT 1
		CHECK (statusInteresse BETWEEN 0 AND 4)
);
GO

CREATE INDEX IX_InteressePerfil_Perfil ON social.InteressePerfil(idPerfil);
CREATE INDEX IX_InteressePerfil_Hashtag ON social.InteressePerfil(idHashtag);
GO

-- tabela de Notificacao que representa as notificações enviadas aos usuários, com informações sobre o perfil que enviou a notificação, o alvo da notificação, o tipo de notificação, a mensagem e o status da notificação
CREATE TABLE operation.Notificacao (
    idNotificacao UNIQUEIDENTIFIER NOT NULL 
		CONSTRAINT PK_Notificacao PRIMARY KEY (idNotificacao),

    idPerfilDestino UNIQUEIDENTIFIER NOT NULL 
		CONSTRAINT FK_Notificacao_Perfil FOREIGN KEY (idPerfilDestino)
			REFERENCES account.Perfil(idPerfil),
    
    -- Arcos
    idEvento UNIQUEIDENTIFIER NULL 
		CONSTRAINT FK_Notificacao_Evento FOREIGN KEY (idEvento)
			REFERENCES business.Evento(idEvento),

    idPublicacao UNIQUEIDENTIFIER NULL 
		CONSTRAINT FK_Notificacao_Publicacao FOREIGN KEY (idPublicacao)
			REFERENCES social.Publicacao(idPublicacao),

    idConquista INT NULL 
		CONSTRAINT FK_Notificacao_Conquista FOREIGN KEY (idConquista)
			REFERENCES gamification.Conquista(idConquista),

    mensagem VARCHAR(255) NOT NULL,
    lida BIT NULL 
		CONSTRAINT DF_Notificacao_Lida DEFAULT 0,

    dataNotificacao DATETIME2 
		CONSTRAINT DF_Notificacao_Data DEFAULT GETDATE(),

	dataLeitura DATETIME2 NULL
		CONSTRAINT DF_Notificacao_DataLeitura DEFAULT GETDATE(),
    
    CONSTRAINT CK_Notificacao_AlvoUnico CHECK (
        (idEvento IS NOT NULL AND idPublicacao IS NULL AND idConquista IS NULL) OR
        (idEvento IS NULL AND idPublicacao IS NOT NULL AND idConquista IS NULL) OR
        (idEvento IS NULL AND idPublicacao IS NULL AND idConquista IS NOT NULL)
    )
);
GO

CREATE INDEX IX_Notificacao_idPerfilDestino ON operation.Notificacao(idPerfilDestino);
GO

--
CREATE TABLE social.Midia (
	idMidia UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Midia PRIMARY KEY (idMidia),

	idRoleItem UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Midia_RoleItem 
			FOREIGN KEY (idRoleItem) REFERENCES dbo.RoleItem(idRoleItem),

	idPublicacao UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Midia_Publicacao 
			FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

	idEstabelecimento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Midia_Estabelecimento 
			FOREIGN KEY (idEstabelecimento) REFERENCES business.Estabelecimento(idEstabelecimento),

	midiaUrl VARCHAR(255) NOT NULL,
	textoAlt VARCHAR(500) NULL,
	statusMidia TINYINT NOT NULL
		CONSTRAINT DF_Midia_statusMidia DEFAULT 1
		CHECK (statusMidia BETWEEN 0 AND 4),
	ordem INT NOT NULL
		CONSTRAINT DF_Midia_Ordem DEFAULT 0,

	CONSTRAINT CHK_Midia_Origem 
		CHECK (idRoleItem IS NOT NULL OR idPublicacao IS NOT NULL OR idEstabelecimento IS NOT NULL)
);
GO

CREATE INDEX IX_Midia_RoleItem ON social.Midia(idRoleItem);
CREATE INDEX IX_Midia_Publicacao ON social.Midia(idPublicacao);
CREATE INDEX IX_Midia_Estabelecimento ON social.Midia(idEstabelecimento);
GO

--
CREATE TABLE social.Colecao (
	idColecao UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT PK_Colecao PRIMARY KEY (idColecao),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_Colecao_Perfil 
			FOREIGN KEY (idPerfil) REFERENCES account.Perfil(idPerfil),

	nomeColecao VARCHAR(255) NOT NULL,
	descricaoColecao VARCHAR(500) NULL,
	visualizacao BIT NOT NULL
		CONSTRAINT DF_Colecao_Visualizacao DEFAULT 0, -- 0: Pública, 1: Privada

	dataCriacao DATETIME2 CONSTRAINT DF_Colecao_Data DEFAULT GETDATE(),
	statusColecao TINYINT NOT NULL
		CONSTRAINT DF_Colecao_statusColecao DEFAULT 1
		CHECK (statusColecao BETWEEN 0 AND 4),

	CONSTRAINT UQ_Colecao_PerfilNome UNIQUE (idPerfil, nomeColecao) -- garantir que cada perfil não tenha coleções com o mesmo nome
);
GO

CREATE INDEX IX_Colecao_Perfil ON social.Colecao(idPerfil);
GO

-- tabela de ColecaoItem que representa os itens de uma coleção, com informações sobre o tipo do item (evento, publicação ou estabelecimento), a data de adição e o status do item na coleção
CREATE TABLE social.ColecaoItem (
    idColecao UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT FK_ColecaoItem_Colecao 
            FOREIGN KEY (idColecao) REFERENCES social.Colecao(idColecao),

    idEvento UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_ColecaoItem_Evento 
            FOREIGN KEY (idEvento) REFERENCES business.Evento(idEvento),

    idPublicacao UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_ColecaoItem_Publicacao 
            FOREIGN KEY (idPublicacao) REFERENCES social.Publicacao(idPublicacao),

    idEstabelecimento UNIQUEIDENTIFIER NULL
        CONSTRAINT FK_ColecaoItem_Estabelecimento 
            FOREIGN KEY (idEstabelecimento) REFERENCES business.Estabelecimento(idEstabelecimento),

    dataAdicao DATETIME2 CONSTRAINT DF_ColecaoItem_Data DEFAULT GETDATE(),

    -- Garante que um item da coleção aponte para apenas uma entidade
    CONSTRAINT CK_ColecaoItem_AlvoUnico CHECK (
        (idEvento IS NOT NULL AND idPublicacao IS NULL AND idEstabelecimento IS NULL) OR
        (idEvento IS NULL AND idPublicacao IS NOT NULL AND idEstabelecimento IS NULL) OR
        (idEvento IS NULL AND idPublicacao IS NULL AND idEstabelecimento IS NOT NULL)
    )
);
GO

CREATE UNIQUE INDEX UQ_ColecaoItem_Evento ON social.ColecaoItem(idColecao, idEvento) WHERE idEvento IS NOT NULL;
CREATE UNIQUE INDEX UQ_ColecaoItem_Publicacao ON social.ColecaoItem(idColecao, idPublicacao) WHERE idPublicacao IS NOT NULL;
CREATE UNIQUE INDEX UQ_ColecaoItem_Estabelecimento ON social.ColecaoItem(idColecao, idEstabelecimento) WHERE idEstabelecimento IS NOT NULL;
GO

-- 
CREATE TABLE gamification.HistoricoXP (
	idHistoricoXP UNIQUEIDENTIFIER
		CONSTRAINT PK_HistoricoXP_HistoricoXP PRIMARY KEY (idHistoricoXP),

	idPerfil UNIQUEIDENTIFIER NOT NULL
		CONSTRAINT FK_HistoricoXP_Perfil FOREIGN KEY (idPerfil)
			REFERENCES account.Perfil (idPerfil),

	idPublicacao UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_HistoricoXP_idPublicacao FOREIGN KEY (idPublicacao)
			REFERENCES social.Publicacao (idPublicacao),

	idEstabelecimento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_HistoricoXP_Estabeleciment FOREIGN KEY (idEstabelecimento)
			REFERENCES business.Estabelecimento (idEstabelecimento),

	idComentario UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_HistoricoXP_Comentario FOREIGN KEY (idComentario)
			REFERENCES social.Comentario (idComentario),
	
	quantidadeXP INT NOT NULL,

	motivo VARCHAR(50) NOT NULL,
	dataGanho DATETIME2 NOT NULL
		CONSTRAINT DF_HistoricoXP_dataGanho DEFAULT GETDATE(),

	CHECK (quantidadeXP > 0), -- garantir que a quantidade de XP seja sempre positiva
	CHECK ((idPublicacao IS NOT NULL AND idEstabelecimento IS NULL AND idComentario IS NULL) OR (idPublicacao IS NULL AND idEstabelecimento IS NOT NULL AND idComentario IS NULL) OR (idPublicacao IS NULL AND idEstabelecimento IS NULL AND idComentario IS NOT NULL)) -- garantir que o registro de XP esteja associado a apenas uma entidade (publicação, estabelecimento ou comentário)
);
GO

--
CREATE TABLE business.TipoLink (
	idTipoLink INT IDENTITY(1,1),
		CONSTRAINT PK_TipoLink_Link PRIMARY KEY (idTipoLink),

	nomeTipo VARCHAR(50) NOT NULL,
	iconeUrl VARCHAR(255) NOT NULL
);
GO

--
CREATE TABLE business.LinkExterno (
	idLink UNIQUEIDENTIFIER
		CONSTRAINT PK_LinkExterno PRIMARY KEY (idLink),

	idTipoLink INT NOT NULL
		CONSTRAINT FK_LinkExterno_TipoLink FOREIGN KEY (idTipoLink)
			REFERENCES business.TipoLink (idTipoLink),

	idPerfil UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_LinkExterno_idPerfil FOREIGN KEY (idPerfil)
			REFERENCES account.Perfil (idPerfil),

	idEstabelecimento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_LinkExterno_idEstabelecimento FOREIGN KEY (idEstabelecimento)
			REFERENCES business.Estabelecimento (idEstabelecimento),

	linkExternoUrl VARCHAR(255) NOT NULL,
	ordem TINYINT NOT NULL
		CONSTRAINT DF_LinkExterno_ordem DEFAULT 1
);
GO

CREATE UNIQUE INDEX UQ_Link_Perfil_Tipo ON business.LinkExterno (idPerfil, idTipoLink) WHERE idPerfil IS NOT NULL;
CREATE UNIQUE INDEX UQ_Link_Estabelecimento_Tipo ON business.LinkExterno (idEstabelecimento, idTipoLink) WHERE idEstabelecimento IS NOT NULL;
GO

-- 
CREATE TABLE commerce.Plano (
    idPlano INT IDENTITY(1,1)
		CONSTRAINT PK_Plano PRIMARY KEY (idPlano),

    nomePlano VARCHAR(50) NOT NULL,
    valor DECIMAL(10,2) NOT NULL,
    duracaoDias INT NOT NULL,
    statusPlano TINYINT NOT NULL
		CONSTRAINT DF_Plano_statusPlano DEFAULT 1,

    descricao VARCHAR(255) NULL
);
GO

-- 
CREATE TABLE commerce.Assinante (
    idAssinante UNIQUEIDENTIFIER
		CONSTRAINT PK_Assinante PRIMARY KEY (idAssinante),

    idPlano INT NOT NULL
		CONSTRAINT FK_Assinante_Plano FOREIGN KEY (idPlano) 
			REFERENCES commerce.Plano(idPlano),
    
    idPerfil UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Assinante_Perfil FOREIGN KEY (idPerfil) 
			REFERENCES account.Perfil(idPerfil),

    idEstabelecimento UNIQUEIDENTIFIER NULL
		CONSTRAINT FK_Assinante_Estabelecimento FOREIGN KEY (idEstabelecimento) 
			REFERENCES business.Estabelecimento(idEstabelecimento),

    dataInicio DATETIME2 NOT NULL
		CONSTRAINT DF_Assinante_dataInicio DEFAULT GETDATE(),

    dataExpiracao DATETIME2 NOT NULL,
    statusAssinatura TINYINT NOT NULL
		CONSTRAINT DF_Assinante_statusAssinatura DEFAULT 1
);
GO

CREATE UNIQUE INDEX UQ_Assinante_Perfil_Ativo ON commerce.Assinante (idPerfil, idPlano) WHERE idPerfil IS NOT NULL AND statusAssinatura = 1;
CREATE UNIQUE INDEX UQ_Assinante_Estab_Ativo ON commerce.Assinante (idEstabelecimento, idPlano) WHERE idEstabelecimento IS NOT NULL AND statusAssinatura = 1;
GO

--
CREATE TABLE operation.ModeracaoFila (
    idModeracao UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_Moderacao PRIMARY KEY (idModeracao),

    idModeradorResponsavel UNIQUEIDENTIFIER NULL
	    CONSTRAINT FK_Moderacao_Usuario FOREIGN KEY (idModeradorResponsavel) 
			REFERENCES auth.Usuario(idUsuario),

    idPublicacaoAlvo UNIQUEIDENTIFIER NULL
		    CONSTRAINT FK_Moderacao_Publicacao FOREIGN KEY (idPublicacaoAlvo) 
				REFERENCES social.Publicacao(idPublicacao),

    idComentarioAlvo UNIQUEIDENTIFIER NULL
		    CONSTRAINT FK_Moderacao_Comentario FOREIGN KEY (idComentarioAlvo) 
				REFERENCES social.Comentario(idComentario),

    idPerfilAlvo UNIQUEIDENTIFIER NULL
		    CONSTRAINT FK_Moderacao_Perfil FOREIGN KEY (idPerfilAlvo) 
				REFERENCES account.Perfil(idPerfil),

    idEstabelecimentoAlvo UNIQUEIDENTIFIER NULL,
		CONSTRAINT FK_Moderacao_Estabelecimento FOREIGN KEY (idEstabelecimentoAlvo) 
			REFERENCES business.Estabelecimento(idEstabelecimento),

    scoreIA DECIMAL(3,2) NOT NULL,
    motivoIA VARCHAR(100) NOT NULL,
    statusModificacao TINYINT NOT NULL 
		CONSTRAINT DF_ModeracaoFila_statusModificacao DEFAULT 1,

    dataCriacao DATETIME2 
		CONSTRAINT DF_ModeracaoFila_dataCriacao DEFAULT GETDATE(),

    CONSTRAINT CHK_ModeracaoAlvo 
		CHECK (idPublicacaoAlvo IS NOT NULL OR idComentarioAlvo IS NOT NULL OR idPerfilAlvo IS NOT NULL OR idEstabelecimentoAlvo IS NOT NULL)
);
GO