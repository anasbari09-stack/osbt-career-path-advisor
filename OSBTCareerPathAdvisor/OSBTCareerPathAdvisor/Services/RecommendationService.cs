namespace OSBTCareerPathAdvisor.Services
{
    public static class RecommendationService
    {
        public static string GetRecommendedProgram(string studyLevel, string topCategory)
        {
            // La même catégorie peut recommander une formation différente selon le niveau choisi.
            if (studyLevel == "Technicien Spécialisé")
            {
                return GetTechnicienSpecialiseProgram(topCategory);
            }

            if (studyLevel == "Licence Pro")
            {
                return GetLicenceProProgram(topCategory);
            }

            if (studyLevel == "Master")
            {
                return GetMasterProgram(topCategory);
            }

            return "Recommandation non disponible";
        }

        private static string GetTechnicienSpecialiseProgram(string topCategory)
        {
            switch (topCategory)
            {
                case "Software":
                    return "Développement Informatique";
                case "Data":
                    return "Informatique Décisionnelle";
                case "Networks":
                    return "Réseaux Informatiques";
                case "Marketing":
                    return "Marketing et Action Commerciale";
                case "Design":
                    return "Design Graphique et Multimédia";
                case "Business":
                    return "Gestion des Entreprises";
                case "Finance":
                    return "Gestion Financière et Comptable";
                case "CommerceLogistics":
                    return "Commerce International et Logistique";
                case "HR":
                    return "Gestion des Ressources Humaines";
                default:
                    return "Développement Informatique";
            }
        }

        private static string GetLicenceProProgram(string topCategory)
        {
            switch (topCategory)
            {
                case "Software":
                    return "Licence Pro Génie Logiciel";
                case "Data":
                    return "Licence Pro Data Analytics";
                case "Networks":
                    return "Licence Pro Réseaux et Sécurité";
                case "Marketing":
                    return "Licence Pro Marketing Digital";
                case "Design":
                    return "Licence Pro Design Digital";
                case "Business":
                    return "Licence Pro Management des Entreprises";
                case "Finance":
                    return "Licence Pro Finance et Comptabilité";
                case "CommerceLogistics":
                    return "Licence Pro Commerce International et Logistique";
                case "HR":
                    return "Licence Pro Gestion des Ressources Humaines";
                default:
                    return "Licence Pro Génie Logiciel";
            }
        }

        private static string GetMasterProgram(string topCategory)
        {
            switch (topCategory)
            {
                case "Software":
                    return "Master Ingénierie Logicielle";
                case "Data":
                    return "Master Big Data et Intelligence Artificielle";
                case "Networks":
                    return "Master Cybersécurité et Réseaux";
                case "Marketing":
                    return "Master Marketing Digital et Communication";
                case "Design":
                    return "Master Design Digital et Expérience Utilisateur";
                case "Business":
                    return "Master Management et Stratégie d'Entreprise";
                case "Finance":
                    return "Master Finance, Audit et Contrôle de Gestion";
                case "CommerceLogistics":
                    return "Master Commerce International et Supply Chain";
                case "HR":
                    return "Master Management des Ressources Humaines";
                default:
                    return "Master Ingénierie Logicielle";
            }
        }
    }
}
