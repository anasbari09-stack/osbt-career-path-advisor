using System.Collections.Generic;
using OSBTCareerPathAdvisor.Models;

namespace OSBTCareerPathAdvisor.Services
{
    public static class QuizData
    {
        public static List<QuizQuestion> GetQuestions()
        {
            // Les questions sont fixes pour le MVP, donc elles restent dans le code.
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = 1,
                    Text = "Quel type de problème aimez-vous résoudre le plus ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Des problèmes techniques et logiques", "Software", 2),
                        CreateOption('B', "Des chiffres, des données et des tendances", "Data", 2),
                        CreateOption('C', "Des problèmes d’organisation d’entreprise", "Business", 2),
                        CreateOption('D', "Des problèmes liés aux personnes et aux équipes", "HR", 2)
                    }
                },
                new QuizQuestion
                {
                    Id = 2,
                    Text = "Quel rôle choisiriez-vous dans un projet scolaire ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Créer une application ou un site web", "Software", 2),
                        CreateOption('B', "Concevoir des affiches, visuels ou interfaces", "Design", 2),
                        CreateOption('C', "Présenter et promouvoir le projet", "Marketing", 2),
                        CreateOption('D', "Organiser les tâches et planifier le travail d’équipe", "Business", 2)
                    }
                },
                new QuizQuestion
                {
                    Id = 3,
                    Text = "Dans quel environnement vous voyez-vous travailler ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Une entreprise technologique ou une équipe de développement", "Software", 2),
                        CreateOption('B', "Une équipe cybersécurité ou infrastructure informatique", "Networks", 2),
                        CreateOption('C', "Une agence de marketing ou de communication", "Marketing", 2),
                        CreateOption('D', "La logistique, l’import/export ou les opérations", "CommerceLogistics", 2)
                    }
                },
                new QuizQuestion
                {
                    Id = 4,
                    Text = "Quelle tâche vous semble la plus intéressante ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Analyser des chiffres pour prendre des décisions", "Data", 2),
                        CreateOption('B', "Gérer des budgets et la comptabilité", "Finance", 2),
                        CreateOption('C', "Étudier le comportement des clients et les besoins du marché", "Marketing", 1, "Business", 1),
                        CreateOption('D', "Organiser le transport ou le commerce international", "CommerceLogistics", 2)
                    }
                },
                new QuizQuestion
                {
                    Id = 5,
                    Text = "Dans quel département aimeriez-vous travailler ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Finance et comptabilité", "Finance", 2),
                        CreateOption('B', "Ressources humaines et recrutement", "HR", 2),
                        CreateOption('C', "Opérations informatiques et réseaux", "Networks", 2),
                        CreateOption('D', "Vente, clients et communication", "Marketing", 1, "CommerceLogistics", 1)
                    }
                },
                new QuizQuestion
                {
                    Id = 6,
                    Text = "Quel domaine technique vous attire le plus ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Applications web et mobiles", "Software", 2),
                        CreateOption('B', "Réseaux, systèmes et sécurité", "Networks", 2),
                        CreateOption('C', "Tableaux de bord et analyse de données", "Data", 2),
                        CreateOption('D', "Création multimédia digitale", "Design", 1, "Marketing", 1)
                    }
                },
                new QuizQuestion
                {
                    Id = 7,
                    Text = "Quel type de travail quotidien préférez-vous ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Créer des visuels et du contenu digital", "Design", 2),
                        CreateOption('B', "Gérer les personnes et résoudre les problèmes au travail", "HR", 2),
                        CreateOption('C', "Travailler avec des factures, rapports et contrôles financiers", "Finance", 2),
                        CreateOption('D', "Planifier la croissance d’une activité et la stratégie d’équipe", "Business", 2)
                    }
                },
                new QuizQuestion
                {
                    Id = 8,
                    Text = "Quel avenir professionnel vous intéresse le plus ?",
                    Options = new List<QuizOption>
                    {
                        CreateOption('A', "Développeur ou ingénieur logiciel", "Software", 2),
                        CreateOption('B', "Analyste de données ou analyste digital", "Data", 2),
                        CreateOption('C', "Manager, entrepreneur ou responsable d’entreprise", "Business", 2),
                        CreateOption('D', "Commerce international, logistique ou opérations", "CommerceLogistics", 2)
                    }
                }
            };
        }

        private static QuizOption CreateOption(char letter, string text, string category, int points)
        {
            return CreateOption(letter, text, category, points, null, 0);
        }

        private static QuizOption CreateOption(
            char letter,
            string text,
            string firstCategory,
            int firstPoints,
            string secondCategory,
            int secondPoints)
        {
            Dictionary<string, int> scoreDeltas = new Dictionary<string, int>();
            scoreDeltas.Add(firstCategory, firstPoints);

            if (!string.IsNullOrEmpty(secondCategory))
            {
                scoreDeltas.Add(secondCategory, secondPoints);
            }

            return new QuizOption
            {
                Letter = letter,
                Text = text,
                ScoreDeltas = scoreDeltas
            };
        }
    }
}
