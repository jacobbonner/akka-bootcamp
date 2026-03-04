using Akka.Actor;
using Akka.Event;
using Akka.WordCounter.Actors;

var myActorSystem = ActorSystem.Create("LocalSystem");
myActorSystem.Log.Info("Hello from the ActorSystem");

var myProps = Props.Create<HelloActor>();
var myActor = myActorSystem.ActorOf(myProps, "MyActor");

myActor.Tell("Hello, World!");

var whatsUp = await myActor.Ask<string>("What's up?");
Console.WriteLine(whatsUp);

var counterActorProps = Props.Create(() => new CounterActor());
var counterActor = myActorSystem.ActorOf(counterActorProps, "CounterActor");
var parserActorProps = Props.Create(() => new ParserActor(counterActor));
var parserActor = myActorSystem.ActorOf(parserActorProps, "ParserActor");

parserActor.Tell(new ProcessDocument("""
                                     Lorem ipsum dolor sit amet, consectetur adipiscing elit,
                                     sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.
                                     Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.
                                     Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.
                                     Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.
                                     """));

var wordCounts = await counterActor.Ask<IDictionary<string, int>>(
    @ref => new FetchCounts(@ref), null, CancellationToken.None); ;

foreach (var (word, count) in wordCounts)
{
    Console.WriteLine("{0}: {1}", word, count);
}

await myActorSystem.Terminate();