using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CognitiveBehavioralTherapyWorksheets : MonoBehaviour
{
    public Text txt;

    private void OnEnable()
    {
        txt.text = "If you’re a therapist looking for ways to guide your client through treatment or a " +
            "hands-on person who loves to learn by doing, there are many cognitive-behavioral therapy worksheets that can help.\n\n" +

            "<b>1. Coping styles worksheet</b>\n\n" +
            "This PDF Coping Styles Formulation Worksheet instructs you or your client to first list any current perceived problems or " +
            "difficulties – “The Problem”. You or your client will work backward to list risk factors above (i.e., why you are more likely " +
            "to experience these problems than someone else) and triggers or events (i.e., the stimulus or source of these problems).\n\n" +

            "Once you have defined the problems and understand why you are struggling with them, you then list coping strategies. " +
            "These are not solutions to your problems, but ways to deal with the effects of those problems that can have a temporary impact." +
            " Next, you list the effectiveness of the coping strategies, such as how they make you feel in the short- and long-term, and the advantages and disadvantages of each strategy.\n\n" +

            "Finally, you move on to listing alternative actions. If your coping strategies are not totally effective against the problems and difficulties that are happening, you are instructed to list other strategies that may work better.\n\n" +
            "This worksheet gets you (or your client) thinking about what you are doing now and whether it is the best way forward.\n\n" +

             "<b>2. ABC functional analysis</b>\n\n"
             + "One popular technique in CBT is ABC functional analysis. Functional analysis helps you (or the client) learn about yourself, " +
             "specifically, what leads to specific behaviors and what consequences result from those behaviors.\n\n" +

             "In the middle of the worksheet is a box labeled “Behaviors.” In this box, you write down any potentially problematic behaviors you want to analyze.\n\n" +

             "On the left side of the worksheet is a box labeled “Antecedents,” in which you or the client write down the factors that preceded a particular behavior. " +
             "These are factors that led up to the behavior under consideration, either directly or indirectly.\n\n" +

             "On the right side is the final box, labeled “Consequences.” This is where you write down what happened as a result of the behavior under consideration. “Consequences” may sound inherently negative, but that’s not necessarily the case; " +
             "some positive consequences can arise from many types of behaviors, even if the same behavior also leads to negative consequences.\n\n" +

             "This ABC Functional Analysis Worksheet can help you or your client to find out whether particular behaviors are adaptive and helpful in striving toward your goals," +
             " or destructive and self-defeating.\n\n" +

              "<b>3. Case formulation worksheet</b>\n\n" +
              "In CBT, there are 4 “P’s” in Case Formulation:\n\n" +

              "Predisposing factors;\n\n" +
              "Precipitating factors;\n\n" +
              "Perpetuating factors; and\n\n" +
              "Protective factors\n\n" +

              "They help us understand what might be leading a perceived problem to arise, and what might prevent them from being tackled effectively.\n\n" +
              "In this worksheet, a therapist will work with their client through 4 steps.\n\n" +
              "First, they identify predisposing factors, which are those external or internal and can add to the likelihood of someone developing a perceived problem (“The Problem”). " +
              "Examples might include genetics, life events, or their temperament.\n\n" +
              "Together, they collaborate to identify precipitating factors, which provide insight into precise events or triggers that lead to “The Problem” presenting itself. " +
              "Then they consider perpetuating factors, to discover what reinforcers may be maintaining the current problem.\n\n" +
              "Last, they identify protective factors, to understand the client’s strengths, social supports, and adaptive behavioral patterns.\n\n" +

               "<b>4. Extended case formulation worksheet</b>\n\n" +
               "This worksheet builds on the last. It helps you or your client address the “Four P Factors” described just above—predisposing, precipitating, perpetuating, and protective factors. " +
               "This formulation process can help you or your client connect the dots between core beliefs, thought patterns, and present behavior.\n\n" +
               "This worksheet presents six boxes on the left of the page (Part A), which should be completed before moving on to the right-hand side of the worksheet (Part B).\n\n" +

               "1.The first box is labeled “The Problem,” and corresponds with the perceived difficulty that your client is experiencing. In this box, you are instructed to write down the events or stimuli that are linked to a certain behavior.\n\n" +
               "2.The next box is labeled “Early Experiences” and corresponds to the predisposing factor. This is where you list the experiences that you had early in life that may have contributed to the behavior.\n\n" +
               "3.The third box is “Core Beliefs,” which is also related to the predisposing factor. This is where you write down some relevant core beliefs you have regarding this behavior. These are beliefs that may not be explicit, but that you believe deep down, such as “I’m bad” or “I’m not good enough.”\n\n" +
               "4.The fourth box is “Conditional assumptions/rules/attitudes,” which is where you list the rules that you adhere to, whether consciously or subconsciously. These implicit or explicit rules can perpetuate the behavior, even if it is not helpful or adaptive. Rules are if-then statements that provide a judgment based on a set of circumstances. For instance, you may have the rule “If I do not do something perfectly, I’m a complete failure.”\n\n" +
               "5.The fifth box is labeled “Maladaptive Coping Strategies” This is where you write down how well these rules are working for you (or not). Are they helping you to be the best you can be? Are they helping you to effectively strive towards your goals?\n\n" +
               "6.Finally, the last box us titled “Positives.” This is where you list the factors that can help you deal with the problematic behavior or thought, and perhaps help you break the perpetuating cycle. These can be things that help you cope once the thought or behavior arises or things that can disrupt the pattern once it is in motion.\n\n" +
               "On the right, there is a flow chart that you can fill out based on how these behaviors and feelings are perpetuated. You are instructed to think of a situation that produces a negative automatic thought and record the emotion and behavior that this thought provokes, as well as the bodily sensations that can result. Filling out this flow chart can help you see what drives your behavior or thought and what results from it.\n\n" +

               "<b>5. Dysfunctional thought record</b>\n\n" +
               "This worksheet is especially helpful for people who struggle with negative thoughts and need to figure out when and why those " +
               "thoughts are most likely to pop up. Learning more about what provokes certain automatic thoughts makes them easier to address and reverse.\n\n" +

               "The worksheet is divided into seven columns:\n\n" +

               "1.On the far left, there is space to write down the date and time a dysfunctional thought arose." +
               "2.The second column is where the situation is listed. The user is instructed to describe the event that led up to the dysfunctional thought in detail." +
               "3.The third column is for the automatic thought. This is where the dysfunctional automatic thought is recorded, along with a rating of belief in the thought on a scale from 0% to 100%." +
               "4.The next column is where the emotion or emotions elicited by this thought are listed, also with a rating of intensity on a scale from 0% to 100%." +
               "5.Use this fifth column to note the dysfunctional thought that will be addressed. Example maladaptive thoughts include distortions such as over-inflating the negative while dismissing the positive of a situation, or overgeneralizing." +
               "6.The second-to-last column is for the user to write down alternative thoughts that are more positive and functional to replace the negative one." +
               "7.Finally, the last column is for the user to write down the outcome of this exercise. Were you able to confront the dysfunctional thought? Did you write down a convincing alternative thought? Did your belief in the thought and/or the intensity of your emotion(s) decrease?" +

               "<b>6. Fact-checking</b>\n\n" +
               "One of my favorite CBT tools is this Fact Checking Thoughts Worksheet because it can be extremely helpful in recognizing that your thoughts are not necessarily true.\n\n" +

               "At the top of this worksheet is an important lesson:\n\n" +
               "Of course, it can be hard to accept this, especially when we are in the throes of a dysfunctional thought or intense emotion. Filling out this worksheet can help you come to this realization.\n\n" +
               "The worksheet includes 16 statements that the user must decide are either fact or opinion. These statements include:\n\n" +


               "I’m a bad person.\n\n" +
               "I failed the test.\n\n" +
               "I’m selfish.\n\n" +
               "I didn’t lend my friend money when they asked.\n\n" +
               "This is not a trick—there is a right answer for each of these statements. (In case you’re wondering, the correct answers for the statements above are as follows: opinion, fact, opinion, fact.)\n\n" +
               "This simple exercise can help the user to see that while we have lots of emotionally charged thoughts, they are not all objective truths. Recognizing the difference between fact and opinion can assist us in challenging the dysfunctional or harmful opinions we have about ourselves and others.\n\n" +

               "<b>7. Cognitive restructuring</b>\n\n" +
               "This worksheet employs the use of Socratic questioning, a technique that can help the user to challenge irrational or illogical thoughts.\n\n" +

               "The first page of the worksheet has a thought bubble for “What I’m Thinking”. You or your client can use this space to write down a specific thought, usually, one you suspect is destructive or irrational.\n\n" +
               "Next, you write down the facts supporting and contradicting this thought as a reality. What facts about this thought being accurate? What facts call it into question? " +
               "Once you have identified the evidence, you can use the last box to make a judgment on this thought, specifically whether it is based on evidence or simply your opinion.\n\n" +

               "The next page is a mind map of Socratic Questions which can be used to further challenge the thought." +
               " You may wish to re-write “What I’m Thinking” in the center so it is easier to challenge the thought against these questions.\n\n" +

               "One question asks whether this thought is truly a black-and-white situation, or whether reality leaves room for shades of gray. This is where you think about (and write down) whether you are using all-or-nothing thinking, for example, or making things unreasonably simple when they are complex.\n\n" +
               "Another asks whether you could be misinterpreting the evidence or making any unverified assumptions. As with all the other bubbles, writing it down will make this exercise more effective.\n\n" +
               "A third bubble instructs you to think about whether other people might have different interpretations of the same situation, and what those interpretations might be.\n\n" +
               "Next, ask yourself whether you are looking at all the relevant evidence or just the evidence that backs up the belief you already hold. Try to be as objective as possible.\n\n" +
               "It also helps to ask yourself whether your thought may an over-inflation of a truth. Some negative thoughts are based in truth but extend past their logical boundaries.\n\n" +
               "You’re also instructed to consider whether you are entertaining this negative thought out of habit or because the facts truly support it.\n\n" +
               "Then, think about how this thought came to you. Was it passed on from someone else? If so, is that person a reliable source of truth?\n\n" +
               "Finally, you complete the worksheet by identifying how likely the scenario your thought brings up actually is, and whether it is the worst-case scenario.\n\n" +
               "These Socratic questions encourage a deep dive into the thoughts that plague you and offer opportunities to analyze and evaluate those thoughts. If you are having thoughts that do not come from a place of truth, this Cognitive Restructuring Worksheet can be an excellent tool for identifying and defusing them.\n\n";
    }
}

