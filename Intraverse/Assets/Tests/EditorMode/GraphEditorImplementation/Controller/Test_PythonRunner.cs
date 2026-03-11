using Intraverse.Common.Services;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.PythonRunnerService
{
    [TestFixture, TestOf(typeof(PythonRunner))]
    public abstract class Test_PythonRunner_Base
    {
        protected IPythonRunner pythonRunner;
        protected List<(string, Type)> inParams;
        protected List<(string, Type)> outParams;

        [SetUp]
        public void Setup()
        {
            this.pythonRunner = new PythonRunner();
            this.inParams = new();
            this.outParams = new();
        }
    }

    public class ErrorHandlingTests : Test_PythonRunner_Base
    {
        [Test]
        public void OnBadAssignThrowException()
        {
            string script = "def f(qqqq : qqqq): qqqqq";
            Assert.Throws<PythonRunnerException>(() => this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams));
        }

        [Test]
        public void OnBadTriggerThrowException()
        {
            string script = "def f(qqqq : qqqq): qqqqq";
            Assert.Throws<PythonRunnerException>(() => this.pythonRunner.Run(script));
        }

        [Test]
        public void OnBadAssignThrowException_Null()
        {
            string script = null;
            Assert.Throws<PythonRunnerException>(() => this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams));
        }

        [Test]
        public void OnBadTriggerThrowException_Null()
        {
            string script = null;
            Assert.Throws<PythonRunnerException>(() => this.pythonRunner.Run(script));
        }
    }

    public class GetFunctionParametersTests : Test_PythonRunner_Base
    {
        [Test]
        public void GetFunctionParameters_Empty()
        {
            string script = "";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(0, this.inParams.Count);
            Assert.AreEqual(0, this.outParams.Count);
        }

        [Test]
        public void GetFunctionParameters_NoMethod()
        {
            string script = "print(\"test\")";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(0, this.inParams.Count);
            Assert.AreEqual(0, this.outParams.Count);
        }

        [Test]
        public void GetFunctionParameters_FunctionWithOneParameter()
        {
            string script = "def f(p : int): print(p)";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(1, this.inParams.Count);
        }

        [Test]
        public void GetFunctionParameters_FunctionWithMultipleParameters()
        {
            string script = "def f(p : int, a : str): print(p)";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(2, this.inParams.Count);
        }

        [Test]
        public void GetFunctionParameters_FunctionWithOneReturnValue()
        {
            string script = "def f() -> int: return 5";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(1, this.outParams.Count);
        }

        [Test]
        public void GetFunctionParameters_FunctionWithMultipleReturnValue()
        {
            string script = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(2, this.outParams.Count);
        }
    }

    public class RunTest : Test_PythonRunner_Base
    {
        [Test]
        public void Run_NoFunction()
        {
            string script = "print(\"test\")";
            this.pythonRunner.Run(script);
        }

        [Test]
        public void Run_NoType()
        {
            string script = "def f(): print(\"test\")";
            this.pythonRunner.Run(script);
        }

        [Test]
        public void Run_FunctionWithOneParameter()
        {
            string script = "def f(p : int): print(p)";
            List<object> args = new() { 1 };
            this.pythonRunner.Run(script, args);
        }

        [Test]
        public void Run_FunctionWithOneReturnValue()
        {
            string script = "def f() -> int: return 5";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> result = this.pythonRunner.Run(script);
            Assert.AreEqual(1, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);
        }

        [Test]
        public void Run_SetAndGetVariable()
        {
            string script = "def f(i : int) -> int: return i";
            List<object> args = new() { 1 };
            List<object> result = this.pythonRunner.Run(script, args);
            Assert.AreEqual(args.Count, result.Count);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(args[0].GetType(), result[0].GetType());
            Assert.AreEqual(typeof(int), result[0].GetType());
            Assert.AreEqual(args[0], result[0]);
        }
    }

    public class GetFunctionParametersTypeTests : Test_PythonRunner_Base
    {
        /// <summary>
        /// Without annotation there is no output parameter.
        /// </summary>
        [Test]
        public void Run_FunctionWithMultipleParameters()
        {
            string script = "def f(p : int, a : int): p + a";

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);

            Assert.AreEqual(2, this.inParams.Count);
            Assert.AreEqual(0, this.outParams.Count);
        }

        /// <summary>
        /// Without annotation there is no output parameter.
        /// </summary>
        [Test]
        public void Run_FunctionWithMultipleParameters_2()
        {
            string script = "def f(p : int, a : int): return p + a";

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);

            Assert.AreEqual(2, this.inParams.Count);
            Assert.AreEqual(0, this.outParams.Count);
        }

        [Test]
        public void GetFunctionParameters_Parameters()
        {
            string script = "def f(p : int, a : str, b : bool, c : float): print(p)";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(typeof(int), this.inParams[0].Item2);
            Assert.AreEqual(typeof(string), this.inParams[1].Item2);
            Assert.AreEqual(typeof(bool), this.inParams[2].Item2);
            Assert.AreEqual(typeof(float), this.inParams[3].Item2);
        }

        [Test]
        public void GetFunctionParameters_Tuple()
        {
            string script = @"from typing import Tuple
def f() -> Tuple[int, str, bool, float]: return 5, ""hello"", True, 3.14";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.AreEqual(typeof(int), this.outParams[0].Item2);
            Assert.AreEqual(typeof(string), this.outParams[1].Item2);
            Assert.AreEqual(typeof(bool), this.outParams[2].Item2);
            Assert.AreEqual(typeof(float), this.outParams[3].Item2);
        }

        [Test]
        public void GetFunctionParameters_List()
        {
            string script = @"from typing import List
def f() -> List[int]: return [5,6,7,8,9]";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            Assert.IsTrue(typeof(IEnumerable<int>).IsAssignableFrom(this.outParams[0].Item2), $"Expected: {typeof(IEnumerable<int>).Name}\n But was: {this.outParams[0].Item2.Name}");
        }
    }

    public class RunTestMultiple : Test_PythonRunner_Base
    {
        [Test]
        public void Run_FunctionWithMultipleParameters()
        {
            string script = "def f(p : int, a : int): p + a";

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);

            List<object> args = new() { 1, 2 };
            List<object> result = this.pythonRunner.Run(script, args);

            Assert.AreEqual(this.outParams.Count, result.Count);
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void Run_FunctionWithMultipleParameters_2()
        {
            string script = "def f(p : int, a : int): return p + a";

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);

            List<object> args = new() { 1, 2 };
            List<object> result = this.pythonRunner.Run(script, args);

            Assert.AreEqual(this.outParams.Count, result.Count);
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void Run_FunctionWithTupleReturnValue()
        {
            string script = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> result = this.pythonRunner.Run(script);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(this.outParams.Count, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);
        }

        [Test]
        public void Run_FunctionWithListReturnValue()
        {
            string script = @"from typing import List
def f() -> List[int]: return [5, 3]";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> result = this.pythonRunner.Run(script);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(this.outParams.Count, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);
        }

        [Test]
        public void Run_FunctionWithListInTupleReturnValue()
        {
            string script = @"from typing import List, Tuple
def f() -> Tuple[int, List[int]]: return 5, [5, 3]";
            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> result = this.pythonRunner.Run(script);
            Assert.AreEqual(2, this.outParams.Count, $"{this.outParams.Select(s => $" - {s.Item1}:{s.Item2}\n").Aggregate((a, b) => a + b)}");
            Assert.AreEqual(this.outParams.Count, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);
        }

        [Test]
        public void Run_FunctionWithByteArrayReturnValue()
        {
            string script = @"def reverse_bytes(data: bytes) -> bytes:
    data = bytes(data)
    return data[::-1]";
            byte[] data = new byte[] { 1, 2, 3 };

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> args = new() { data };
            List<object> result = this.pythonRunner.Run(script, args);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(this.outParams.Count, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);

            for (int i = 0; i < data.Length; i++)
                Assert.AreEqual(data[i], (result.First() as byte[])[data.Length - 1 - i]);
        }

        [Test]
        public void Run_FunctionWithByteArrayReturnValue_2()
        {
            string script = @"def reverse_bytes(data: bytearray) -> bytearray:
    data = bytearray(data)
    return data[::-1]";
            byte[] data = new byte[] { 1, 2, 3 };

            this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
            List<object> args = new() { data };
            List<object> result = this.pythonRunner.Run(script, args);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(this.outParams.Count, result.Count);
            foreach ((object value, (string, Type) outParam) in result.Zip(this.outParams, (a, b) => (a, b)))
                Assert.AreEqual(outParam.Item2.Name, value.GetType().Name);

            for (int i = 0; i < data.Length; i++)
                Assert.AreEqual(data[i], (result.First() as byte[])[data.Length - 1 - i]);
        }
    }

    public class RunComplexCase : Test_PythonRunner_Base
    {
        [Test]
        public void Run_ComplexCase()
        {
            string script = "\"\"\"\r\nNœud CollabToKB_Local - Récupère les fichiers JSON d'un dossier local et les transforme en Metadata.\r\n\r\nCe nœud :\r\n1. Instancie IntraverseService avec les paramètres fournis (uniquement user_token)\r\n2. Lit les fichiers JSON depuis un dossier local\r\n3. Pour chaque fichier (collaborator) :\r\n   - Crée un AddonData avec tag \"collaborator\"\r\n   - Crée des AddonData pour les skills (tag \"skill\") en évitant les doublons\r\n   - Crée des AddonData pour les projets (tag \"experience\")\r\n   - Crée des Edges pour les relations collaborator -> skill et collaborator -> experience\r\n\"\"\"\r\nfrom typing import List, Dict, Any, Optional, Tuple\r\nimport asyncio\r\nimport json\r\nimport os\r\nfrom connectors.intraverse_service import IntraverseService\r\nfrom connectors.metadata.models.addon_data import AddonData\r\nfrom connectors.metadata.models.graph_edge import GraphEdge\r\n\r\n\r\nasync def CollabToKB_Local(\r\n    proxy_url: str,\r\n    metadata_url: str,\r\n    portal_url: str,\r\n    user_token: str,\r\n    local_folder_path: str,\r\n    kb_id: str,\r\n    api_key: Optional[str] = None\r\n) -> Tuple[bool, int, int, List[str]]:\r\n    \"\"\"\r\n    Récupère les fichiers JSON d'un dossier local et les transforme en Metadata.\r\n    \r\n    Ce nœud instancie IntraverseService avec uniquement un user_token pour l'authentification,\r\n    lit les fichiers JSON depuis le dossier local spécifié et les transforme en Metadata dans\r\n    la Knowledge Base indiquée.\r\n    \r\n    Pour chaque fichier JSON (collaborator) :\r\n    - Crée un AddonData avec tag \"collaborator\" (sans position, avec résumé généré par LLM)\r\n    - Crée un AddonData pour le JobTitle (tag \"jobtitle\") en évitant les doublons par label\r\n    - Crée des AddonData pour les skills (tag \"skill\") en évitant les doublons par label\r\n    - Crée des AddonData pour les projets (tag \"experience\")\r\n    - Crée des Edges pour les relations collaborator -> jobtitle\r\n    - Crée des Edges pour les relations collaborator -> skill (avec proficiency-level)\r\n    - Crée des Edges pour les relations collaborator -> experience\r\n    \r\n    Args:\r\n        proxy_url: URL du service proxy Intraverse\r\n        metadata_url: URL du service metadata Intraverse\r\n        portal_url: URL du portail Intraverse\r\n        user_token: Token d'authentification utilisateur\r\n        local_folder_path: Chemin vers le dossier local contenant les fichiers JSON\r\n        kb_id: Identifiant de la Knowledge Base (collection_id) où insérer les métadonnées\r\n        api_key: Clé API optionnelle\r\n    \r\n    Returns:\r\n        Tuple contenant :\r\n            - bool: Indique si l'opération a réussi\r\n            - int: Nombre de fichiers traités\r\n            - int: Nombre de métadonnées insérées (collaborators + jobtitles + skills + experiences)\r\n            - List[str]: Liste des erreurs éventuelles\r\n    \"\"\"\r\n    \r\n    async def _get_all_skills_by_label(\r\n        service: Any,\r\n        kb_id: str,\r\n        skill_label: str\r\n    ) -> Optional[AddonData]:\r\n        \"\"\"\r\n        Recherche une skill existante par son label.\r\n        \r\n        Args:\r\n            service: AddonDataService instance\r\n            kb_id: Knowledge Base ID\r\n            skill_label: Label de la skill à rechercher\r\n        \r\n        Returns:\r\n            AddonData de la skill si trouvée, None sinon\r\n        \"\"\"\r\n        try:\r\n            all_data = await service.get_all(\r\n                collection_id=kb_id,\r\n                tags=[\"skill\"],\r\n                with_vector=False\r\n            )\r\n            for data in all_data:\r\n                if data.label == skill_label:\r\n                    return data\r\n        except Exception:\r\n            pass\r\n        return None\r\n    \r\n    async def _get_all_jobtitles_by_label(\r\n        service: Any,\r\n        kb_id: str,\r\n        jobtitle_label: str\r\n    ) -> Optional[AddonData]:\r\n        \"\"\"\r\n        Recherche un JobTitle existant par son label.\r\n        \r\n        Args:\r\n            service: AddonDataService instance\r\n            kb_id: Knowledge Base ID\r\n            jobtitle_label: Label du JobTitle à rechercher\r\n        \r\n        Returns:\r\n            AddonData du JobTitle si trouvé, None sinon\r\n        \"\"\"\r\n        try:\r\n            all_data = await service.get_all(\r\n                collection_id=kb_id,\r\n                tags=[\"jobtitle\"],\r\n                with_vector=False\r\n            )\r\n            for data in all_data:\r\n                if data.label == jobtitle_label:\r\n                    return data\r\n        except Exception:\r\n            pass\r\n        return None\r\n    \r\n    async def _generate_collaborator_summary(\r\n        intraverse_service: IntraverseService,\r\n        job_title: str,\r\n        skills: List[Dict[str, Any]],\r\n        projects: List[Dict[str, Any]]\r\n    ) -> Optional[str]:\r\n        \"\"\"\r\n        Génère un résumé d'une phrase du collaborateur en utilisant un LLM.\r\n        \r\n        Args:\r\n            intraverse_service: Instance d'IntraverseService\r\n            job_title: Titre du poste\r\n            skills: Liste des compétences avec leur niveau de maîtrise\r\n            projects: Liste des projets/expériences\r\n        \r\n        Returns:\r\n            Résumé généré ou None en cas d'erreur\r\n        \"\"\"\r\n        try:\r\n            # Construire la liste des compétences\r\n            skills_text = \", \".join([skill.get(\"name\", \"\") for skill in skills])\r\n            \r\n            # Construire la liste des expériences\r\n            projects_text = \", \".join([\r\n                project.get(\"customer\", \"Unknown\") \r\n                for project in projects \r\n                if project.get(\"customer\")\r\n            ])\r\n            \r\n            # Construire le prompt\r\n            prompt = f\"\"\"Génère un résumé professionnel en une seule phrase en français pour ce profil :\r\n- Poste : {job_title}\r\n- Compétences : {skills_text if skills_text else \"Aucune compétence spécifiée\"}\r\n- Expériences (clients) : {projects_text if projects_text else \"Aucune expérience spécifiée\"}\r\n\r\nLe résumé doit être de la forme : \"un [poste] avec des compétences en [compétences principales] et [nombre] mission(s) sur [clients principaux]\".\r\nExemple : \"un développeur senior avec des compétences en Python, React et Docker et 3 missions sur InsuranceCo, TechCorp et FinanceBank\".\r\n\r\nRéponds uniquement avec le résumé, sans introduction ni explication.\"\"\"\r\n\r\n            payload = {\r\n                \"messages\": [\r\n                    {\r\n                        \"role\": \"user\",\r\n                        \"content\": prompt\r\n                    }\r\n                ],\r\n                \"temperature\": 0.3,\r\n                \"max_tokens\": 200\r\n            }\r\n            \r\n            print(f\"[DEBUG] Génération du résumé avec LLM pour {job_title}...\")\r\n            response = await intraverse_service.getCompletion(payload, model=\"gpt-4o\")\r\n            \r\n            # Extraire le contenu de la réponse\r\n            if isinstance(response, tuple) and len(response) == 2:\r\n                usage, message = response\r\n                if usage == \"error\" or message is None:\r\n                    print(f\"[DEBUG] Erreur retournée par getCompletion pour le résumé\")\r\n                    return None\r\n                \r\n                if isinstance(message, dict):\r\n                    content = message.get(\"content\", \"\")\r\n                    if content:\r\n                        return content.strip()\r\n                    if \"text\" in message:\r\n                        return message[\"text\"].strip()\r\n                elif isinstance(message, str):\r\n                    return message.strip()\r\n            elif isinstance(response, dict):\r\n                if \"choices\" in response and len(response[\"choices\"]) > 0:\r\n                    content = response[\"choices\"][0].get(\"message\", {}).get(\"content\", \"\")\r\n                    if content:\r\n                        return content.strip()\r\n                elif \"content\" in response:\r\n                    return response[\"content\"].strip()\r\n                elif \"text\" in response:\r\n                    return response[\"text\"].strip()\r\n            elif isinstance(response, str):\r\n                return response.strip()\r\n            \r\n            print(f\"[DEBUG] Format de réponse non reconnu pour le résumé: {type(response)}\")\r\n            return None\r\n            \r\n        except Exception as e:\r\n            print(f\"[DEBUG] Erreur lors de la génération du résumé: {e}\")\r\n            import traceback\r\n            traceback.print_exc()\r\n            return None\r\n    \r\n    async def _process_collaborator_file(\r\n        service: Any,\r\n        intraverse_service: IntraverseService,\r\n        kb_id: str,\r\n        collaborator_data: Dict[str, Any]\r\n    ) -> Tuple[Optional[str], Dict[str, str], int, List[str]]:\r\n        \"\"\"\r\n        Traite un fichier collaborator et crée les AddonData et Edges nécessaires.\r\n        \r\n        Args:\r\n            service: AddonDataService instance\r\n            intraverse_service: Instance d'IntraverseService pour LLM et embeddings\r\n            kb_id: Knowledge Base ID\r\n            collaborator_data: Données du collaborator depuis le JSON\r\n        \r\n        Returns:\r\n            Tuple contenant :\r\n                - ID du collaborator créé (ou None en cas d'erreur)\r\n                - Dictionnaire mapping skill_name -> skill_id\r\n                - Nombre de métadonnées insérées (collaborator + nouvelles skills + experiences + jobtitle)\r\n                - Liste des erreurs\r\n        \"\"\"\r\n        errors: List[str] = []\r\n        skill_id_map: Dict[str, str] = {}\r\n        inserted_count = 0\r\n        \r\n        try:\r\n            # Extraire le job title (position) avant de le retirer\r\n            job_title = collaborator_data.get(\"position\")\r\n            \r\n            # Créer ou récupérer le JobTitle\r\n            jobtitle_id = null\r\n            if job_title:\r\n                existing_jobtitle = await _get_all_jobtitles_by_label(service, kb_id, job_title)\r\n                \r\n                if existing_jobtitle:\r\n                    jobtitle_id = existing_jobtitle.id\r\n                else:\r\n                    # Créer le JobTitle\r\n                    jobtitle_text = json.dumps({\r\n                        \"title\": job_title\r\n                    }, ensure_ascii=False)\r\n                    \r\n                    # Créer l'embedding pour le JobTitle\r\n                    print(f\"[DEBUG] Création de l'embedding pour le JobTitle {job_title}...\")\r\n                    jobtitle_vector = await intraverse_service.createEmbedding(job_title, model=\"ada\")\r\n                    if not jobtitle_vector or len(jobtitle_vector) == 0:\r\n                        print(f\"[DEBUG] ATTENTION: Échec de la création de l'embedding pour le JobTitle {job_title}\")\r\n                        jobtitle_vector = null\r\n                    \r\n                    jobtitle_addon = AddonData(\r\n                        tags=[\"jobtitle\"],\r\n                        label=job_title,\r\n                        text=jobtitle_text,\r\n                        vector=jobtitle_vector\r\n                    )\r\n                    \r\n                    jobtitle_result = await service.insert(\r\n                        collection_id=kb_id,\r\n                        data=jobtitle_addon\r\n                    )\r\n                    \r\n                    if not jobtitle_result or not jobtitle_result.id:\r\n                        errors.append(f\"Échec de l'insertion du JobTitle {job_title}\")\r\n                    else:\r\n                        jobtitle_id = jobtitle_result.id\r\n                        inserted_count += 1  # Nouveau JobTitle inséré\r\n            \r\n            # Créer l'AddonData pour le collaborator\r\n            # Propriétés principales dans text (sans position)\r\n            collaborator_text = json.dumps({\r\n                \"id\": collaborator_data.get(\"id\"),\r\n                \"first-name\": collaborator_data.get(\"first-name\"),\r\n                \"last-name\": collaborator_data.get(\"last-name\"),\r\n                \"email\": collaborator_data.get(\"email\")\r\n            }, ensure_ascii=False)\r\n            \r\n            # Propriétés additionnelles dans extra_fields\r\n            extra_fields: Dict[str, Any] = {}\r\n            #if collaborator_data.get(\"cv-link\"):\r\n            #    extra_fields[\"cv-link\"] = collaborator_data.get(\"cv-link\")\r\n            if collaborator_data.get(\"availability-date\"):\r\n                extra_fields[\"availability-date\"] = collaborator_data.get(\"availability-date\")\r\n            #if collaborator_data.get(\"availability-status\") is not None:\r\n            #    extra_fields[\"availability-status\"] = collaborator_data.get(\"availability-status\")\r\n            #if collaborator_data.get(\"profit-center\"):\r\n            #    extra_fields[\"profit-center\"] = collaborator_data.get(\"profit-center\")\r\n            #if collaborator_data.get(\"years-of-experience\") is not None:\r\n            #    extra_fields[\"years-of-experience\"] = collaborator_data.get(\"years-of-experience\")\r\n            #if collaborator_data.get(\"location\"):\r\n            #    extra_fields[\"location\"] = collaborator_data.get(\"location\")\r\n            #if collaborator_data.get(\"manager\"):\r\n            #    extra_fields[\"manager\"] = collaborator_data.get(\"manager\")\r\n\r\n            collaborator_label = f\"{collaborator_data.get('first-name', '')} {collaborator_data.get('last-name', '')}\".strip()\r\n            if not collaborator_label:\r\n                collaborator_label = collaborator_data.get(\"email\", f\"Collaborator {collaborator_data.get('id')}\")\r\n            \r\n            # Générer un résumé avec LLM pour créer le vector\r\n            skills = collaborator_data.get(\"skills\", [])\r\n            projects = collaborator_data.get(\"projects\", [])\r\n            summary = await _generate_collaborator_summary(\r\n                intraverse_service,\r\n                job_title or \"Non spécifié\",\r\n                skills,\r\n                projects\r\n            )\r\n            \r\n            # Créer l'embedding à partir du résumé\r\n            collaborator_vector = null\r\n            if summary:\r\n                print(f\"[DEBUG] Création de l'embedding pour le collaborator à partir du résumé...\")\r\n                collaborator_vector = await intraverse_service.createEmbedding(summary, model=\"ada\")\r\n                if not collaborator_vector or len(collaborator_vector) == 0:\r\n                    print(f\"[DEBUG] ATTENTION: Échec de la création de l'embedding pour le collaborator\")\r\n                    collaborator_vector = null\r\n            else:\r\n                print(f\"[DEBUG] ATTENTION: Aucun résumé généré, pas de vector pour le collaborator\")\r\n            \r\n            # Ajouter le résumé dans extra_fields\r\n            if summary:\r\n                if extra_fields is null:\r\n                    extra_fields = {}\r\n                extra_fields[\"summary\"] = summary\r\n            \r\n            collaborator_addon = AddonData(\r\n                tags=[\"collaborator\"],\r\n                label=collaborator_label,\r\n                text=collaborator_text,\r\n                vector=collaborator_vector,\r\n                extra_fields=extra_fields if extra_fields else None\r\n            )\r\n            print(f\"[DEBUG] Insertion du collaborator {collaborator_label}...\")\r\n            \r\n            # Insérer le collaborator\r\n            collaborator_result = await service.insert(\r\n                collection_id=kb_id,\r\n                data=collaborator_addon\r\n            )\r\n            \r\n            print(f\"[DEBUG] ID du collaborator {collaborator_result.id}...\")\r\n            if not collaborator_result or not collaborator_result.id:\r\n                errors.append(f\"Échec de l'insertion du collaborator {collaborator_data.get('id')}\")\r\n                return (None, skill_id_map, inserted_count, errors)\r\n            \r\n            collaborator_id = collaborator_result.id\r\n            inserted_count += 1  # Collaborator inséré\r\n            \r\n            # Créer l'Edge collaborator -> jobtitle\r\n            if jobtitle_id:\r\n                jobtitle_edge = GraphEdge(\r\n                    input_id=collaborator_id,\r\n                    input_collection=kb_id,\r\n                    output_id=jobtitle_id,\r\n                    output_collection=kb_id,\r\n                    label=\"has_jobtitle\",\r\n                    data=\"{}\"\r\n                )\r\n                \r\n                try:\r\n                    edge_result = await service.insert_edge(\r\n                        collection_id=kb_id,\r\n                        edge=jobtitle_edge\r\n                    )\r\n                    print(f\"[DEBUG] Edge collaborator->jobtitle créé: {collaborator_id} -> {jobtitle_id} (label: has_jobtitle)\")\r\n                except Exception as e:\r\n                    import traceback\r\n                    print(f\"\\n[ERROR] Stacktrace pour l'erreur lors de la création de l'edge collaborator->jobtitle:\")\r\n                    traceback.print_exc()\r\n                    errors.append(f\"Erreur lors de la création de l'edge collaborator->jobtitle: {str(e)}\")\r\n            \r\n            # Traiter les skills\r\n            skills = collaborator_data.get(\"skills\", [])\r\n            for skill_data in skills:\r\n                skill_name = skill_data.get(\"name\")\r\n                if not skill_name:\r\n                    continue\r\n                \r\n                proficiency_level = skill_data.get(\"proficiency-level\")\r\n                \r\n                # Vérifier si la skill existe déjà\r\n                existing_skill = await _get_all_skills_by_label(service, kb_id, skill_name)\r\n                \r\n                if existing_skill:\r\n                    skill_id = existing_skill.id\r\n                else:\r\n                    # Créer la skill\r\n                    skill_text = json.dumps({\r\n                        \"name\": skill_name\r\n                    }, ensure_ascii=False)\r\n                    \r\n                    # Créer l'embedding pour la skill\r\n                    print(f\"[DEBUG] Création de l'embedding pour la skill {skill_name}...\")\r\n                    skill_vector = await intraverse_service.createEmbedding(skill_name, model=\"ada\")\r\n                    if not skill_vector or len(skill_vector) == 0:\r\n                        print(f\"[DEBUG] ATTENTION: Échec de la création de l'embedding pour la skill {skill_name}\")\r\n                        skill_vector = null\r\n                    \r\n                    skill_addon = AddonData(\r\n                        tags=[\"skill\"],\r\n                        label=skill_name,\r\n                        text=skill_text,\r\n                        vector=skill_vector\r\n                    )\r\n                    \r\n                    skill_result = await service.insert(\r\n                        collection_id=kb_id,\r\n                        data=skill_addon\r\n                    )\r\n                    \r\n                    if not skill_result or not skill_result.id:\r\n                        errors.append(f\"Échec de l'insertion de la skill {skill_name}\")\r\n                        continue\r\n                    \r\n                    skill_id = skill_result.id\r\n                    inserted_count += 1  # Nouvelle skill insérée\r\n                \r\n                skill_id_map[skill_name] = skill_id\r\n                \r\n                # Créer l'Edge collaborator -> skill avec proficiency-level\r\n                skill_edge = GraphEdge(\r\n                    input_id=collaborator_id,\r\n                    input_collection=kb_id,\r\n                    output_id=skill_id,\r\n                    output_collection=kb_id,\r\n                    label=\"has_skill\",\r\n                    data=str(proficiency_level) if proficiency_level is not None else \"\"\r\n                )\r\n                \r\n                try:\r\n                    edge_result = await service.insert_edge(\r\n                        collection_id=kb_id,\r\n                        edge=skill_edge\r\n                    )\r\n                    print(f\"[DEBUG] Edge collaborator->skill créé: {collaborator_id} -> {skill_id} (label: has_skill)\")\r\n                    \r\n                    # Vérifier que l'edge a bien été créé\r\n                    try:\r\n                        all_edges = await service.get_all_edges(\r\n                            collection_id=kb_id,\r\n                            input_id=collaborator_id,\r\n                            label=\"has_skill\"\r\n                        )\r\n                        print(f\"[DEBUG] Vérification: {len(all_edges)} edge(s) 'has_skill' trouvé(s) pour collaborator {collaborator_id}\")\r\n                    except Exception as verify_e:\r\n                        print(f\"[DEBUG] Erreur lors de la vérification des edges: {verify_e}\")\r\n                except Exception as e:\r\n                    import traceback\r\n                    print(f\"\\n[ERROR] Stacktrace pour l'erreur lors de la création de l'edge collaborator->skill {skill_name}:\")\r\n                    traceback.print_exc()\r\n                    errors.append(f\"Erreur lors de la création de l'edge collaborator->skill {skill_name}: {str(e)}\")\r\n            \r\n            # Traiter les projets (experiences)\r\n            projects = collaborator_data.get(\"projects\", [])\r\n            for project_data in projects:\r\n                project_text = json.dumps({\r\n                    \"customer\": project_data.get(\"customer\"),\r\n                    \"start-date\": project_data.get(\"start-date\"),\r\n                    \"end-date\": project_data.get(\"end-date\"),\r\n                    \"description\": project_data.get(\"description\"),\r\n                    \"location\": project_data.get(\"location\")\r\n                }, ensure_ascii=False)\r\n                \r\n                project_label = f\"{project_data.get('customer', 'Unknown')} - {project_data.get('start-date', '')}\"\r\n                \r\n                # Créer l'embedding pour l'experience à partir de la description\r\n                project_description = project_data.get(\"description\", \"\")\r\n                project_vector = null\r\n                if project_description:\r\n                    print(f\"[DEBUG] Création de l'embedding pour l'experience {project_label}...\")\r\n                    project_vector = await intraverse_service.createEmbedding(project_description, model=\"ada\")\r\n                    if not project_vector or len(project_vector) == 0:\r\n                        print(f\"[DEBUG] ATTENTION: Échec de la création de l'embedding pour l'experience {project_label}\")\r\n                        project_vector = null\r\n                \r\n                project_addon = AddonData(\r\n                    tags=[\"experience\"],\r\n                    label=project_label,\r\n                    text=project_text,\r\n                    vector=project_vector\r\n                )\r\n                \r\n                project_result = await service.insert(\r\n                    collection_id=kb_id,\r\n                    data=project_addon\r\n                )\r\n                \r\n                if not project_result or not project_result.id:\r\n                    errors.append(f\"Échec de l'insertion du projet {project_label}\")\r\n                    continue\r\n                \r\n                project_id = project_result.id\r\n                inserted_count += 1  # Experience insérée\r\n                \r\n                # Créer l'Edge collaborator -> experience\r\n                experience_edge = GraphEdge(\r\n                    input_id=collaborator_id,\r\n                    input_collection=kb_id,\r\n                    output_id=project_id,\r\n                    output_collection=kb_id,\r\n                    label=\"has_experience\",\r\n                    data=\"{}\"\r\n                )\r\n                \r\n                try:\r\n                    edge_result = await service.insert_edge(\r\n                        collection_id=kb_id,\r\n                        edge=experience_edge\r\n                    )\r\n                    print(f\"[DEBUG] Edge collaborator->experience créé: {collaborator_id} -> {project_id} (label: has_experience)\")\r\n                    \r\n                    # Vérifier que l'edge a bien été créé\r\n                    try:\r\n                        all_edges = await service.get_all_edges(\r\n                            collection_id=kb_id,\r\n                            input_id=collaborator_id,\r\n                            label=\"has_experience\"\r\n                        )\r\n                        print(f\"[DEBUG] Vérification: {len(all_edges)} edge(s) 'has_experience' trouvé(s) pour collaborator {collaborator_id}\")\r\n                    except Exception as verify_e:\r\n                        print(f\"[DEBUG] Erreur lors de la vérification des edges: {verify_e}\")\r\n                except Exception as e:\r\n                    import traceback\r\n                    print(f\"\\n[ERROR] Stacktrace pour l'erreur lors de la création de l'edge collaborator->experience {project_label}:\")\r\n                    traceback.print_exc()\r\n                    errors.append(f\"Erreur lors de la création de l'edge collaborator->experience {project_label}: {str(e)}\")\r\n            \r\n            return (collaborator_id, skill_id_map, inserted_count, errors)\r\n            \r\n        except Exception as e:\r\n            import traceback\r\n            collaborator_id_info = collaborator_data.get('id', 'Unknown')\r\n            collaborator_name = f\"{collaborator_data.get('first-name', '')} {collaborator_data.get('last-name', '')}\".strip() or collaborator_data.get('email', 'Unknown')\r\n            print(f\"\\n[ERROR] Stacktrace complète pour l'erreur lors du traitement du collaborator:\")\r\n            print(f\"  Collaborator ID: {collaborator_id_info}\")\r\n            print(f\"  Collaborator Name: {collaborator_name}\")\r\n            traceback.print_exc()\r\n            errors.append(f\"Erreur lors du traitement du collaborator {collaborator_name} (ID: {collaborator_id_info}): {str(e)}\")\r\n            return (None, skill_id_map, inserted_count, errors)\r\n    \r\n    async def _get_local_files(\r\n        local_folder_path: str\r\n    ) -> List[Dict[str, Any]]:\r\n        \"\"\"\r\n        Lit les fichiers JSON depuis un dossier local.\r\n        \r\n        Args:\r\n            local_folder_path: Chemin vers le dossier local contenant les fichiers JSON\r\n        \r\n        Returns:\r\n            Liste des fichiers JSON parsés\r\n        \"\"\"\r\n        files: List[Dict[str, Any]] = []\r\n        \r\n        try:\r\n            # Vérifier que le dossier existe\r\n            if not os.path.exists(local_folder_path):\r\n                raise Exception(f\"Le dossier {local_folder_path} n'existe pas\")\r\n            \r\n            if not os.path.isdir(local_folder_path):\r\n                raise Exception(f\"Le chemin {local_folder_path} n'est pas un dossier\")\r\n            \r\n            print(f\"\\n[DEBUG] Lecture des fichiers JSON depuis le dossier local:\")\r\n            print(f\"  Chemin: {local_folder_path}\")\r\n            \r\n            # Lister tous les fichiers JSON dans le dossier\r\n            json_files_count = 0\r\n            for filename in os.listdir(local_folder_path):\r\n                file_path = os.path.join(local_folder_path, filename)\r\n                \r\n                # Ne traiter que les fichiers (pas les sous-dossiers)\r\n                if not os.path.isfile(file_path):\r\n                    continue\r\n                \r\n                # Ne traiter que les fichiers JSON\r\n                if not filename.lower().endswith(\".json\"):\r\n                    print(f\"  Fichier non JSON ignoré: {filename}\")\r\n                    continue\r\n                \r\n                json_files_count += 1\r\n                print(f\"  Fichier JSON trouvé: {filename}\")\r\n                \r\n                try:\r\n                    # Lire et parser le fichier JSON\r\n                    with open(file_path, 'r', encoding='utf-8') as f:\r\n                        file_content = f.read()\r\n                    \r\n                    # Parser le JSON\r\n                    try:\r\n                        parsed = json.loads(file_content)\r\n                        if isinstance(parsed, dict):\r\n                            files.append(parsed)\r\n                            print(f\"  ✓ Fichier JSON parsé et ajouté (dict)\")\r\n                        elif isinstance(parsed, list):\r\n                            # Si c'est une liste, ajouter chaque élément\r\n                            files.extend([item for item in parsed if isinstance(item, dict)])\r\n                            print(f\"  ✓ {len([item for item in parsed if isinstance(item, dict)])} éléments parsés et ajoutés (list)\")\r\n                        else:\r\n                            print(f\"  ✗ Type de contenu non géré: {type(parsed)}\")\r\n                    except json.JSONDecodeError as e:\r\n                        print(f\"  ✗ Erreur de parsing JSON: {e}\")\r\n                        continue\r\n                        \r\n                except Exception as e:\r\n                    # Continuer avec le fichier suivant en cas d'erreur\r\n                    print(f\"  ✗ Erreur lors de la lecture du fichier {filename}: {e}\")\r\n                    import traceback\r\n                    traceback.print_exc()\r\n                    continue\r\n            \r\n            print(f\"\\n[DEBUG] Résumé:\")\r\n            print(f\"  Fichiers JSON trouvés: {json_files_count}\")\r\n            print(f\"  Fichiers JSON parsés avec succès: {len(files)}\")\r\n            \r\n        except Exception as e:\r\n            print(f\"\\n[DEBUG] Exception dans _get_local_files: {e}\")\r\n            import traceback\r\n            traceback.print_exc()\r\n            raise Exception(f\"Erreur lors de la lecture des fichiers locaux: {str(e)}\")\r\n        \r\n        return files\r\n    \r\n    errors: List[str] = []\r\n    files_processed = 0\r\n    metadata_inserted = 0\r\n    \r\n    async def _process_all_files():\r\n        nonlocal errors, files_processed, metadata_inserted\r\n        \r\n        try:\r\n            # Instancier IntraverseService avec uniquement user_token\r\n            intraverse_service = IntraverseService(\r\n                proxyurl=proxy_url,\r\n                metadataurl=metadata_url,\r\n                portalurl=portal_url,\r\n                apikey=api_key,\r\n                usertoken=user_token,\r\n                servicetoken=None\r\n            )\r\n            \r\n            # Lire les fichiers JSON depuis le dossier local\r\n            print(f\"\\n[DEBUG] Début de la lecture des fichiers locaux\")\r\n            print(f\"  local_folder_path: {local_folder_path}\")\r\n            try:\r\n                files = await _get_local_files(local_folder_path)\r\n                print(f\"\\n[DEBUG] Lecture terminée: {len(files)} fichiers JSON récupérés\")\r\n            except Exception as e:\r\n                print(f\"\\n[DEBUG] Exception lors de la lecture: {e}\")\r\n                import traceback\r\n                traceback.print_exc()\r\n                errors.append(f\"Erreur lors de la lecture des fichiers locaux: {str(e)}\")\r\n                return\r\n            \r\n            # Traiter chaque fichier\r\n            for file_data in files:\r\n                try:\r\n                    files_processed += 1\r\n                    \r\n                    # Vérifier que c'est un JSON valide de collaborator\r\n                    if not isinstance(file_data, dict):\r\n                        errors.append(f\"Le fichier {files_processed} n'est pas un dictionnaire valide\")\r\n                        continue\r\n                    \r\n                    # Traiter le collaborator et créer les AddonData et Edges\r\n                    collaborator_id, skill_ids, file_inserted_count, file_errors = await _process_collaborator_file(\r\n                        intraverse_service.AddonDataService,\r\n                        intraverse_service,\r\n                        kb_id,\r\n                        file_data\r\n                    )\r\n                    \r\n                    errors.extend(file_errors)\r\n                    metadata_inserted += file_inserted_count\r\n                    \r\n                except Exception as e:\r\n                    import traceback\r\n                    print(f\"\\n[ERROR] Stacktrace complète pour l'erreur lors du traitement du fichier {files_processed}:\")\r\n                    traceback.print_exc()\r\n                    errors.append(f\"Erreur lors du traitement du fichier {files_processed}: {str(e)}\")\r\n        \r\n        except Exception as e:\r\n            import traceback\r\n            print(f\"\\n[ERROR] Stacktrace complète pour l'erreur lors de l'initialisation:\")\r\n            traceback.print_exc()\r\n            errors.append(f\"Erreur lors de l'initialisation: {str(e)}\")\r\n    \r\n    # Exécuter la fonction async\r\n    await _process_all_files()\r\n    \r\n    success = len(errors) == 0\r\n    return (success, files_processed, metadata_inserted, errors)\r\n";

            try
            {
                this.pythonRunner.GetFunctionParameters(script, this.inParams, this.outParams);
                foreach ((string Name, Type Type) param in this.inParams)
                    UnityEngine.Debug.Log($"Input parameter: {param.Name} of type {param.Type}");
                foreach ((string Name, Type Type) param in this.outParams)
                    UnityEngine.Debug.Log($"Output parameter: {param.Name} of type {param.Type}");

            }
            catch (Exception ex)
            {
                Assert.Fail($"Exception thrown while getting function parameters: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}