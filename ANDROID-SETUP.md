# Preparação para Android

Este diretório é um projeto Unity 2022.3.62f3. As configurações de Player foram preparadas para Android arm64, backend IL2CPP, Android mínimo 6.0 (API 23), permissão de internet e identificador `com.mrlana69.miami2022`. As cenas de inicialização existentes continuam sendo `LoadScene` e `Merge`.

Nenhuma compilação foi executada. Para abrir o projeto, use Unity 2022.3.62f3 com o módulo Android Build Support, incluindo Android SDK & NDK Tools e OpenJDK. No Unity, selecione Android como plataforma de build antes de gerar o pacote.

## Dependências que precisam de verificação

O repositório não inclui arquivos Android `.aar`, `.jar` ou `.so` dos SDKs nativos. Há código para integrações de anúncios/Adverty, Google Sign-In e notificações. Recursos que dependam desses SDKs podem não funcionar até que as dependências corretas sejam restauradas e configuradas. Recursos online também podem depender de endpoints e credenciais do jogo original.

O identificador de pacote é provisório e deve ser trocado por um identificador controlado pelo responsável pelo app antes de qualquer distribuição. Este preparo não confirma compilação, execução em dispositivo nem compatibilidade integral das integrações.


## Desativado nesta preparação Android

As compras reais e chamadas do Game Center foram desativadas no caminho Android. O projeto mantém essas funcionalidades separadas das demais plataformas. O shader transparente empacotado agora tem fallback para aparelhos que não suportem sua implementação OpenGL ES original.
