using Chat.Shared.Data;
using Chat.Shared.Services;
using Editor.Shared.Data;
using Editor.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Klyroo.Templates.Tests;

// BL0016 asks for a try/catch around calls to the browser: here the class is the browser.
#pragma warning disable BL0016

/// <summary>
/// The local storage behind the Chat and Editor templates, in a browser that refuses (full or blocked): the stores let the error through, as their interfaces say, because the
/// states act on it. A store that keeps it to itself makes the app say "Saved" about a text that is lost.
/// </summary>
public class LocalStorageStoreTests
{
    /// <summary>A browser where the module loads and every function of it named in <paramref name="refused"/> throws, as setItem does when the storage is full.</summary>
    private sealed class Browser(params string[] refused) : IJSRuntime, IJSObjectReference
    {
        public List<string> Calls { get; } = [];

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => Answer<TValue>(identifier);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => Answer<TValue>(identifier);

        private ValueTask<TValue> Answer<TValue>(string identifier)
        {
            Calls.Add(identifier);
            if (refused.Contains(identifier))
            {
                return ValueTask.FromException<TValue>(new JSException("QuotaExceededError"));
            }
            object? result = identifier switch
            {
                "import" => this,
                "loadAll" => """{"conversations":[],"model":null,"utcOffsetMinutes":0}""",
                "loadIndex" => """{"entries":[],"utcOffsetMinutes":0}""",
                "searchDocuments" => "[]",
                _ => null,
            };
            return ValueTask.FromResult((TValue)result!);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class Address : NavigationManager
    {
        public Address() => Initialize("https://host.test/", "https://host.test/");
    }

    private static DocumentState Documents(Browser browser) => new(new LocalStorageDocumentStore(browser, new Address()));

    private static ConversationState Conversations(Browser browser) => new(new LocalStorageConversationStore(browser, new Address()));

    [Fact]
    public async Task A_document_the_browser_did_not_keep_is_not_reported_as_saved()
    {
        await using var state = Documents(new Browser("store"));
        await state.LoadAsync();
        var document = await state.CreateAsync("Trip plan");

        Assert.Equal(SaveResult.StorageFailed, await state.UpdateHtmlAsync(document, "<p>Book the train</p>"));

        Assert.False(state.StorageAvailable);
        Assert.False(document.Persisted);
        Assert.Contains(document, state.Items);
    }

    [Fact]
    public async Task No_stored_document_is_removed_to_make_room_for_one_the_browser_refused()
    {
        var browser = new Browser("store");
        await using var state = Documents(browser);
        await state.LoadAsync();

        for (var i = 0; i <= DocumentLimits.MaxDocuments; i++)
        {
            await state.CreateAsync($"Document {i}");
        }

        Assert.DoesNotContain("remove", browser.Calls);
    }

    [Fact]
    public async Task A_storage_of_documents_that_cannot_be_read_is_not_taken_for_an_empty_one()
    {
        await using var state = Documents(new Browser("loadIndex"));

        await state.LoadAsync();

        Assert.True(state.Loaded);
        Assert.False(state.StorageAvailable);
    }

    [Fact]
    public async Task A_document_that_cannot_be_read_now_is_not_taken_for_a_deleted_one()
    {
        var store = new LocalStorageDocumentStore(new Browser("loadDocument"), new Address());

        await Assert.ThrowsAsync<JSException>(() => store.LoadAsync(new Document().Id));
    }

    [Fact]
    public async Task A_conversation_the_browser_did_not_keep_is_not_reported_as_saved()
    {
        var state = Conversations(new Browser("store"));
        await state.LoadAsync();
        var conversation = new Conversation { Title = "Trains" };

        Assert.False(await state.SaveAsync(conversation));

        Assert.False(state.StorageAvailable);
        Assert.Contains(conversation, state.Items);
    }

    [Fact]
    public async Task A_storage_of_conversations_that_cannot_be_read_is_not_taken_for_an_empty_one()
    {
        var state = Conversations(new Browser("loadAll"));

        await state.LoadAsync();

        Assert.True(state.Loaded);
        Assert.False(state.StorageAvailable);
    }
}
