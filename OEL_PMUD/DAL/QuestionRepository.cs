using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class QuestionRepository
    {
        public void EnsureSeededData()
        {
            SeedQuestionsIfEmpty();
            SeedOptionsIfEmpty();
        }

        private void SeedQuestionsIfEmpty()
        {
            try
            {
                using var db = new Appdbcontext();
                if (!db.Questions.Any() && db.Topics.Any())
                {
                    var topics = db.Topics.OrderBy(t => t.Id).ToList();
                    var random = new Random();
                    var sampleQuestions = new List<Question>();

                    var topicQuestionPools = new[]
                    {
                        new[] {
                            Tuple.Create("What document is mandatory for international air travel?", "Fill in the blank"),
                            Tuple.Create("Which term describes traveling to natural areas with conservation efforts?", "Multiple Choice"),
                            Tuple.Create("What does 'all-inclusive resort' usually mean?", "Multiple Choice"),
                            Tuple.Create("Which booking platform is commonly used for hotel reservations?", "Multiple Choice"),
                            Tuple.Create("International flights do not require a passport.", "True/False"),
                            Tuple.Create("What does 'jet lag' refer to after a long flight?", "Fill in the blank"),
                            Tuple.Create("Which term describes a short trip for pleasure or education?", "Multiple Choice"),
                            Tuple.Create("A boarding pass is required to pass airport security and board the plane.", "True/False"),
                            Tuple.Create("What does 'customs declaration' involve when entering a country?", "Fill in the blank"),
                            Tuple.Create("Which luggage type is permitted as cabin baggage on most flights?", "Multiple Choice")
                        },
                        new[] {
                            Tuple.Create("What is the main objective of a final-year academic project?", "Fill in the blank"),
                            Tuple.Create("Which facility on campus is primarily used for research and reading?", "Multiple Choice"),
                            Tuple.Create("What does GPA stand for in the academic grading system?", "Fill in the blank"),
                            Tuple.Create("How do students usually submit their assignments digitally?", "Fill in the blank"),
                            Tuple.Create("An academic advisor helps students plan their course schedules.", "True/False"),
                            Tuple.Create("Which exam assesses English proficiency for international communication?", "Multiple Choice"),
                            Tuple.Create("What is a syllabus designed to outline for a course?", "Fill in the blank"),
                            Tuple.Create("Collaborative teamwork is discouraged in university projects.", "True/False"),
                            Tuple.Create("What does plagiarism mean in academic writing?", "Fill in the blank"),
                            Tuple.Create("What is the purpose of a university lecture?", "Fill in the blank")
                        },
                        new[] {
                            Tuple.Create("What is the primary purpose of a corporate meeting agenda?", "Fill in the blank"),
                            Tuple.Create("Which department manages employee payroll and benefits?", "Multiple Choice"),
                            Tuple.Create("What does the acronym ROI stand for in business investments?", "Fill in the blank"),
                            Tuple.Create("A formal resignation letter should never be submitted in writing.", "True/False"),
                            Tuple.Create("What is the main goal of a marketing strategy?", "Fill in the blank"),
                            Tuple.Create("What does B2B stand for in commercial transactions?", "Fill in the blank"),
                            Tuple.Create("Key Performance Indicators (KPIs) are used to measure company performance.", "True/False"),
                            Tuple.Create("What is a supply chain in corporate operations?", "Fill in the blank"),
                            Tuple.Create("How do you write a professional follow-up email after an interview?", "Fill in the blank"),
                            Tuple.Create("What is the difference between revenue and net profit?", "Multiple Choice")
                        },
                        new[] {
                            Tuple.Create("What are the health benefits of maintaining a daily morning routine?", "Fill in the blank"),
                            Tuple.Create("Which hobby is known for enhancing creativity and manual dexterity?", "Multiple Choice"),
                            Tuple.Create("Adults are generally recommended to get 7 to 9 hours of sleep nightly.", "True/False"),
                            Tuple.Create("What is the advantage of practicing mindfulness or meditation?", "Fill in the blank"),
                            Tuple.Create("Which physical activity is best for cardiovascular endurance?", "Multiple Choice"),
                            Tuple.Create("Time management helps increase daily stress levels.", "True/False"),
                            Tuple.Create("What is a popular leisure activity for relaxing on weekends?", "Multiple Choice"),
                            Tuple.Create("Balanced nutrition is essential for maintaining daily energy.", "True/False"),
                            Tuple.Create("How can reading books daily improve cognitive function?", "Fill in the blank"),
                            Tuple.Create("What is the benefit of keeping a personal journal?", "Fill in the blank")
                        },
                        new[] {
                            Tuple.Create("What is the main benefit of cloud computing for enterprises?", "Fill in the blank"),
                            Tuple.Create("Which programming language is widely used for Android app development?", "Multiple Choice"),
                            Tuple.Create("What does DBMS stand for in software database management?", "Fill in the blank"),
                            Tuple.Create("Version control systems like Git help developers track code changes.", "True/False"),
                            Tuple.Create("What is the primary function of an operating system?", "Fill in the blank"),
                            Tuple.Create("Phishing is a cyber threat that involves tricking users into revealing passwords.", "True/False"),
                            Tuple.Create("What does API stand for in software engineering?", "Fill in the blank"),
                            Tuple.Create("Responsive design is unimportant for modern web applications.", "True/False"),
                            Tuple.Create("What is the difference between front-end and back-end development?", "Multiple Choice"),
                            Tuple.Create("What is the role of a database foreign key constraint?", "Fill in the blank")
                        },
                        new[] {
                            Tuple.Create("Regular hydration is crucial during high-intensity workouts.", "True/False"),
                            Tuple.Create("What is the primary goal of strength training exercises?", "Fill in the blank"),
                            Tuple.Create("Which food group is the primary source of sustained energy?", "Multiple Choice"),
                            Tuple.Create("Aerobic exercise has a negative impact on heart health.", "True/False"),
                            Tuple.Create("What is the purpose of stretching before a workout session?", "Fill in the blank"),
                            Tuple.Create("Adequate rest is important for muscle recovery after exercise.", "True/False"),
                            Tuple.Create("What does BMI stand for in health assessments?", "Fill in the blank"),
                            Tuple.Create("Which nutrient is essential for repairing body tissues?", "Multiple Choice"),
                            Tuple.Create("Chronic stress can negatively affect physical health.", "True/False"),
                            Tuple.Create("What are the benefits of eating green vegetables daily?", "Fill in the blank")
                        },
                        new[] {
                            Tuple.Create("Plastic recycling is vital for protecting marine ecosystems.", "True/False"),
                            Tuple.Create("Which renewable energy source harnesses power from wind?", "Multiple Choice"),
                            Tuple.Create("Human activities are a major driver of global climate change.", "True/False"),
                            Tuple.Create("What is the significance of preserving endangered wildlife species?", "Fill in the blank"),
                            Tuple.Create("Trees contribute to reducing atmospheric carbon dioxide.", "True/False"),
                            Tuple.Create("What does sustainable development mean for future generations?", "Fill in the blank"),
                            Tuple.Create("Which practice helps conserve water resources at home?", "Multiple Choice"),
                            Tuple.Create("Deforestation has a positive impact on natural animal habitats.", "True/False"),
                            Tuple.Create("Solar panels are considered eco-friendly energy solutions.", "True/False"),
                            Tuple.Create("What is the purpose of establishing national parks?", "Fill in the blank")
                        },
                        new[] {
                            Tuple.Create("What is the grammatical function of an adjective in a sentence?", "Fill in the blank"),
                            Tuple.Create("Choose the correct past tense of the irregular verb 'run'.", "Multiple Choice"),
                            Tuple.Create("A complex sentence consists of an independent clause and at least one dependent clause.", "True/False"),
                            Tuple.Create("How do you correctly use punctuation in direct quotations?", "Fill in the blank"),
                            Tuple.Create("What is a synonym for the word 'abundant'?", "Multiple Choice"),
                            Tuple.Create("Active voice emphasizes the receiver of the action rather than the doer.", "True/False"),
                            Tuple.Create("Which part of speech expresses an action or state of being?", "Multiple Choice"),
                            Tuple.Create("What is an antonym for the word 'transparent'?", "Multiple Choice"),
                            Tuple.Create("Compound words form by combining two or more separate words.", "True/False"),
                            Tuple.Create("What is the purpose of using transitional words in essays?", "Fill in the blank")
                        }
                    };

                    int count = Math.Min(topics.Count, topicQuestionPools.Length);
                    for (int tIndex = 0; tIndex < count; tIndex++)
                    {
                        int currentTopicId = topics[tIndex].Id;
                        foreach (var item in topicQuestionPools[tIndex])
                        {
                            sampleQuestions.Add(new Question
                            {
                                Content = item.Item1,
                                Topicid = currentTopicId,
                                Questiontype = item.Item2,
                                Difficulty = random.Next(1, 4),
                                Createdat = DateTime.Now
                            });
                        }
                    }

                    db.Questions.AddRange(sampleQuestions);
                    db.SaveChanges();
                }
            }
            catch
            {
                // Bỏ qua lỗi ngầm khi seed
            }
        }

        private void SeedOptionsIfEmpty()
        {
            try
            {
                using var db = new Appdbcontext();
                if (!db.Options.Any() && db.Questions.Any())
                {
                    var questions = db.Questions.ToList();
                    var sampleOptions = new List<Option>();

                    foreach (var q in questions)
                    {
                        string content = q.Content ?? string.Empty;
                        string qType = q.Questiontype?.Trim().ToLower() ?? string.Empty;

                        if (qType.Contains("true") || qType.Contains("false"))
                        {
                            bool isTrueAnswer = !(
                                content.Contains("do not require a passport") ||
                                content.Contains("discouraged") ||
                                content.Contains("never be submitted") ||
                                content.Contains("negative impact") ||
                                content.Contains("unimportant") ||
                                content.Contains("increase daily stress") ||
                                content.Contains("receiver of the action")
                            );

                            sampleOptions.Add(new Option { Optiontext = "True", Iscorrect = isTrueAnswer, Questionid = q.Id });
                            sampleOptions.Add(new Option { Optiontext = "False", Iscorrect = !isTrueAnswer, Questionid = q.Id });
                        }
                        else if (qType.Contains("fill") || qType.Contains("blank") || qType.Contains("short"))
                        {
                            string keyword = "Passport";
                            if (content.Contains("mandatory for international air travel")) keyword = "Passport";
                            else if (content.Contains("jet lag")) keyword = "Fatigue and sleep schedule disruption";
                            else if (content.Contains("customs declaration")) keyword = "Carried goods and currency";
                            else if (content.Contains("final-year academic project")) keyword = "Practical application and research";
                            else if (content.Contains("GPA stand for")) keyword = "Grade Point Average";
                            else if (content.Contains("submit their assignments")) keyword = "Learning management system";
                            else if (content.Contains("syllabus designed")) keyword = "Course objectives and schedule";
                            else if (content.Contains("plagiarism mean")) keyword = "Copying intellectual property";
                            else if (content.Contains("university lecture")) keyword = "Knowledge delivery";
                            else if (content.Contains("meeting agenda")) keyword = "Discussion topics";
                            else if (content.Contains("ROI stand for")) keyword = "Return on Investment";
                            else if (content.Contains("marketing strategy")) keyword = "Promoting products";
                            else if (content.Contains("B2B stand for")) keyword = "Business to Business";
                            else if (content.Contains("supply chain")) keyword = "Goods distribution network";
                            else if (content.Contains("follow-up email")) keyword = "Gratitude and recap";
                            else if (content.Contains("morning routine")) keyword = "Productivity and focus";
                            else if (content.Contains("mindfulness or meditation")) keyword = "Stress reduction";
                            else if (content.Contains("reading books daily")) keyword = "Vocabulary and cognitive skills";
                            else if (content.Contains("personal journal")) keyword = "Self-reflection";
                            else if (content.Contains("cloud computing")) keyword = "Remote data access";
                            else if (content.Contains("DBMS stand for")) keyword = "Database Management System";
                            else if (content.Contains("operating system")) keyword = "Manage hardware and software";
                            else if (content.Contains("API stand for")) keyword = "Application Programming Interface";
                            else if (content.Contains("foreign key constraint")) keyword = "Referential integrity";
                            else if (content.Contains("strength training")) keyword = "Build muscle mass";
                            else if (content.Contains("stretching before")) keyword = "Improve flexibility";
                            else if (content.Contains("BMI stand for")) keyword = "Body Mass Index";
                            else if (content.Contains("green vegetables")) keyword = "Vitamins and fiber";
                            else if (content.Contains("preserving endangered wildlife")) keyword = "Maintain biodiversity";
                            else if (content.Contains("sustainable development")) keyword = "Resource balance for future";
                            else if (content.Contains("adjective in a sentence")) keyword = "Modify a noun";
                            else if (content.Contains("punctuation in direct quotations")) keyword = "Quotation marks";
                            else if (content.Contains("transitional words")) keyword = "Connect ideas smoothly";

                            sampleOptions.Add(new Option { Optiontext = keyword, Iscorrect = true, Questionid = q.Id });
                        }
                        else
                        {
                            if (content.Contains("natural areas with conservation efforts"))
                            {
                                sampleOptions.Add(new Option { Optiontext = "Ecotourism", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Mass tourism", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Business travel", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Space tourism", Iscorrect = false, Questionid = q.Id });
                            }
                            else if (content.Contains("all-inclusive resort"))
                            {
                                sampleOptions.Add(new Option { Optiontext = "Meals, drinks, and activities included", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Only room accommodation included", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "No food or beverage provided", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Pay per individual facility usage", Iscorrect = false, Questionid = q.Id });
                            }
                            else if (content.Contains("booking platform is commonly used"))
                            {
                                sampleOptions.Add(new Option { Optiontext = "Booking.com", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "GitHub", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Spotify", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Adobe Photoshop", Iscorrect = false, Questionid = q.Id });
                            }
                            else if (content.Contains("short trip for pleasure or education"))
                            {
                                sampleOptions.Add(new Option { Optiontext = "Excursion", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Migration", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Commute", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Permanent relocation", Iscorrect = false, Questionid = q.Id });
                            }
                            else if (content.Contains("luggage type is permitted as cabin baggage"))
                            {
                                sampleOptions.Add(new Option { Optiontext = "Small carry-on backpack", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Oversized shipping trunk", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Heavy industrial machinery", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Large furniture crate", Iscorrect = false, Questionid = q.Id });
                            }
                            else
                            {
                                sampleOptions.Add(new Option { Optiontext = "Option A (Correct)", Iscorrect = true, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Option B", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Option C", Iscorrect = false, Questionid = q.Id });
                                sampleOptions.Add(new Option { Optiontext = "Option D", Iscorrect = false, Questionid = q.Id });
                            }
                        }
                    }

                    db.Options.AddRange(sampleOptions);
                    db.SaveChanges();
                }
            }
            catch
            {
                // Bỏ qua lỗi ngầm khi seed
            }
        }

        public List<TopicOptionDTO> GetAllTopics()
        {
            using var db = new Appdbcontext();
            return db.Topics
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .Select(t => new TopicOptionDTO
                {
                    TopicId = t.Id,
                    Name = t.Name ?? string.Empty
                })
                .ToList();
        }

        public List<QuestionDTO> GetAllQuestions(int? topicId = null)
        {
            using var db = new Appdbcontext();

            var query = db.Questions
                .AsNoTracking()
                .Include(q => q.Options)
                .AsQueryable();

            if (topicId.HasValue && topicId.Value > 0)
            {
                query = query.Where(q => q.Topicid == topicId.Value);
            }

            var questions = query
                .OrderByDescending(q => q.Id)
                .ToList();

            var topicDict = db.Topics
                .AsNoTracking()
                .ToDictionary(t => t.Id, t => t.Name ?? string.Empty);

            return questions.Select(q => new QuestionDTO
            {
                Id = q.Id,
                Topicid = q.Topicid,
                TopicName = topicDict.TryGetValue(q.Topicid, out var tName) ? tName : string.Empty,
                Content = q.Content ?? string.Empty,
                Questiontype = q.Questiontype ?? string.Empty,
                Options = (q.Options ?? new List<Option>()).Select(o => new OptionDTO
                {
                    Id = o.Id,
                    Questionid = o.Questionid,
                    Optiontext = o.Optiontext ?? string.Empty,
                    Iscorrect = o.Iscorrect == true
                }).ToList()
            }).ToList();
        }

        public int AddQuestion(int topicId, string content, string questionType, int difficulty = 1)
        {
            using var db = new Appdbcontext();
            var question = new Question
            {
                Topicid = topicId,
                Content = content,
                Questiontype = questionType,
                Difficulty = difficulty,
                Createdat = DateTime.Now
            };

            db.Questions.Add(question);
            db.SaveChanges();
            return question.Id;
        }

        public void UpdateQuestion(int questionId, int topicId, string content, string questionType, int difficulty = 1)
        {
            using var db = new Appdbcontext();
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Topicid = topicId;
            question.Content = content;
            question.Questiontype = questionType;
            question.Difficulty = difficulty;
            db.SaveChanges();
        }

        public void DeleteQuestion(int questionId)
        {
            using var db = new Appdbcontext();
            var links = db.ExamQuestions.Where(eq => eq.Questionid == questionId).ToList();
            db.ExamQuestions.RemoveRange(links);

            var options = db.Options.Where(o => o.Questionid == questionId).ToList();
            db.Options.RemoveRange(options);

            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question != null)
            {
                db.Questions.Remove(question);
            }

            db.SaveChanges();
        }

        public List<OptionDTO> GetOptionsByQuestionId(int questionId)
        {
            using var db = new Appdbcontext();
            return db.Options
                .AsNoTracking()
                .Where(o => o.Questionid == questionId)
                .OrderBy(o => o.Id)
                .Select(o => new OptionDTO
                {
                    Id = o.Id,
                    Questionid = o.Questionid,
                    Optiontext = o.Optiontext ?? string.Empty,
                    Iscorrect = o.Iscorrect == true
                })
                .ToList();
        }

        public int AddOption(int questionId, string optionText, bool isCorrect)
        {
            using var db = new Appdbcontext();
            var newOpt = new Option
            {
                Questionid = questionId,
                Optiontext = optionText,
                Iscorrect = isCorrect
            };
            db.Options.Add(newOpt);
            db.SaveChanges();
            return newOpt.Id;
        }

        public void UpdateOption(int optionId, string optionText, bool isCorrect)
        {
            using var db = new Appdbcontext();
            var opt = db.Options.FirstOrDefault(x => x.Id == optionId);
            if (opt == null) return;

            opt.Optiontext = optionText;
            opt.Iscorrect = isCorrect;
            db.SaveChanges();
        }

        public void DeleteOption(int optionId)
        {
            using var db = new Appdbcontext();
            var opt = db.Options.FirstOrDefault(x => x.Id == optionId);
            if (opt == null) return;

            db.Options.Remove(opt);
            db.SaveChanges();
        }
    }
}
