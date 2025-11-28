using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CognitiveDistortionsManage : MonoBehaviour
{
    public Text txt;


    private void OnEnable()
    {
        txt.text = "Many of the most popular and effective cognitive-behavioral therapy " +
            "techniques are applied to what psychologists call “cognitive distortions,” inaccurate " +
            "thoughts that reinforce negative thought patterns or emotions (Grohol, 2016).  \n\n" +
            "There are 15 main cognitive distortions that can plague even the most balanced thinkers.\n\n" +

            "<b>1.Filtering</b>\n\n" +
            "Filtering refers to the way a person can ignore all of the positive and good things in " +
            "life to focus solely on the negative. " +
            "It’s the trap of dwelling on a single negative aspect of a situation, even when surrounded by an abundance of good things.\n\n" +

             "<b>2. Polarized thinking / Black-and-white thinking</b>\n\n"
             + "This cognitive distortion is all-or-nothing thinking, with no room " +
             "for complexity or nuance—everything’s either black or white, never shades of gray. \n\n " +
             "If you don’t perform perfectly in some area, then you may see yourself as a total failure " +
             "instead of simply recognizing that you may be unskilled in one area.+\n\n" +

              "<b>3. Overgeneralization</b>\n\n" +
              "Overgeneralization is taking a single incident or point in time and using it as the sole piece of evidence for a broad conclusion.\n\n" +
              "For example, someone who overgeneralizes could bomb an important job interview and instead of brushing it off as one bad experience and" +
              " trying again, they conclude that they are terrible at interviewing and will never get a job offer.\n\n" +

               "<b>4. Jumping to conclusions</b>\n\n" +
               "Similar to overgeneralization, this distortion involves faulty reasoning in how one makes conclusions." +
               " Unlike overgeneralizing one incident, jumping to conclusions refers to the tendency to be sure of something without any evidence at all.\n\n" +
               "For example, we might be convinced that someone dislikes us without having any real evidence, or we might believe that our fears will come true before we have a chance to really find out.\n\n" +

               "<b>5. Catastrophizing / Magnifying or Minimizing</b>\n\n" +
               "This distortion involves expecting that the worst will happen or has happened, " +
               "based on an incident that is nowhere near as catastrophic as it is made out to be. " +
               "For example, you may make a small mistake at work and be convinced that it will ruin the project you are working on, " +
               "that your boss will be furious, and that you’ll lose your job.\n\n" +

               "Alternatively, one might minimize the importance of positive things, such as an accomplishment at work or a desirable personal characteristic.\n\n" +

               "<b>6. Personalization</b>\n\n" +
               "This is a distortion where an individual believes that everything they do has an impact on external events or other people, " +
               "no matter how irrational that may be. A person with this distortion will feel that he or she has an exaggerated role " +
               "in the bad things that happen around them.\n\n" +

               "For instance, a person may believe that arriving a few minutes late to a meeting led to it being derailed and that everything would have been fine if they were on time.\n\n" +

               "<b>7. Control fallacies</b>\n\n" +
               "This distortion involves feeling like everything that happens to you is either a result of purely external forces or entirely due to your own actions. " +
               "Sometimes what happens to us is due to forces we can’t control, " +
               "and sometimes what it’s due to our own actions, but the distortion is assuming that it is always one or the other.\n\n" +

               "We might assume that difficult coworkers are to blame for our own less-than-stellar work, or " +
               "alternatively assume that every mistake another person makes is because of something we did.\n\n" +

               "<b>8. Fallacy of fairness</b>\n\n" +
               "We are often concerned about fairness, but this concern can be taken to extremes. " +
               "As we all know, life is not always fair. The person who goes through life looking " +
               "for fairness in all their experiences will end up resentful and unhappy.\n\n" +

               "Sometimes things will go our way, and sometimes they will not, regardless of how fair it may seem.\n\n" +

              "<b>9. Blaming</b>\n\n" +
              "When things don’t go our way, there are many ways we can explain or assign responsibility for the outcome." +
              " One method of assigning responsibility is blaming others for what goes wrong.\n\n" +
              "Sometimes we may blame others for making us feel or act a certain way, but this is a cognitive distortion. Only you are responsible for the way you feel or act.\n\n" +

              "<b>10. “Shoulds”</b>\n\n" +
              "“Shoulds” refer to the implicit or explicit rules we have about how we and others should behave. When others break our rules, we are upset. When we break our own rules," +
              " we feel guilty. For example, we may have an unofficial rule that customer service representatives should always be accommodating to the customer.\n\n" +

              "When we interact with a customer service representative that is not immediately accommodating, we might get angry." +
              " If we have an implicit rule that we are irresponsible if we spend money on unnecessary things," +
              " we may feel exceedingly guilty when we spend even a small amount of money on something we don’t need.\n\n" +

               "<b>11. Emotional reasoning</b>\n\n" +
               "This distortion involves thinking that if we feel a certain way, it must be true. For example, " +
               "if we feel unattractive or uninteresting in the current moment, we think we are unattractive or uninteresting. This cognitive distortion boils down to:\n" +
               "I feel it, therefore it must be true.” \n\n" +

               "Clearly, our emotions are not always indicative of the objective truth, but it can be difficult to look past how we feel.\n\n" +

               "<b>12. Fallacy of change</b>\n\n" +
               "The fallacy of change lies in expecting other people to change as it suits us. This ties into the feeling that our happiness depends on other people, " +
               "and their unwillingness or inability to change, even if we demand it, keeps us from being happy.\n\n" +
               "This is a damaging way to think because no one is responsible for our own happiness except ourselves.\n\n" +

                "<b>13. Global labeling / mislabeling</b>\n\n" +
                "This cognitive distortion is an extreme form of generalizing, in which we generalize one or two instances or qualities into a global judgment. " +
                "For example, if we fail at a specific task, we may conclude that we are a total failure in not only that area but all areas.\n\n" +

                "Alternatively, when a stranger says something a bit rude, we may conclude that he or she is an unfriendly person in general. Mislabeling is specific " +
                "to using exaggerated and emotionally loaded language, such as saying a woman has abandoned " +
                "her children when she leaves her children with a babysitter to enjoy a night out.\n\n" +

                "<b>14. Always being right</b>\n\n" +
                "While we all enjoy being right, this distortion makes us think we must be right, that being wrong is unacceptable.\n\n" +
                "We may believe that being right is more important than the feelings of others, being able to admit when we’ve made a mistake or being fair and objective.\n\n" +

                "<b>15. Heaven’s Reward Fallacy</b>\n\n" +
                "This distortion involves expecting that any sacrifice or self-denial will pay off. We may consider this karma, " +
                "and expect that karma will always immediately reward us for our good deeds. This results in feelings of" +
                " bitterness when we do not receive our reward (Grohol, 2016).\n\n" +
                "Many tools and techniques found in cognitive behavioral therapy are intended to address or reverse these cognitive distortions.\n\n";
    }
}
