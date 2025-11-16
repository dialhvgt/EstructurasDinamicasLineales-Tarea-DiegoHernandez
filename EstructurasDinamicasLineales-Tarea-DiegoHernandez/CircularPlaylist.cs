using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

public class CircularPlaylist
{
    private class Node
    {
        public Song Song { get; set; }
        public Node Next { get; set; }
        public Node Previous { get; set; }
    }

    private Node _head;
    private Node _tail;
    private Node _current;
    private int _count;

    public int Count => _count;
    public Song CurrentSong => _current?.Song;

    public void AddLast(Song song)
    {
        Node newNode = new Node { Song = song };
        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
            _head.Next = _head;
            _head.Previous = _head;
            _current = _head;
        }
        else
        {
            newNode.Previous = _tail;
            newNode.Next = _head;
            _tail.Next = newNode;
            _head.Previous = newNode;
            _tail = newNode;
        }
        _count++;
    }

    public bool RemoveById(Guid id)
    {
        if (_head == null) return false;

        Node current = _head;
        do
        {
            if (current.Song.Id == id)
            {
                if (_count == 1)
                {
                    _head = null;
                    _tail = null;
                    _current = null;
                }
                else
                {
                    current.Previous.Next = current.Next;
                    current.Next.Previous = current.Previous;

                    if (current == _head)
                        _head = current.Next;
                    if (current == _tail)
                        _tail = current.Previous;
                    if (current == _current)
                        _current = current.Next;
                }
                _count--;
                return true;
            }
            current = current.Next;
        } while (current != _head);

        return false;
    }

    public Song Next()
    {
        if (_current == null) return null;
        _current = _current.Next;
        return _current.Song;
    }

    public Song Prev()
    {
        if (_current == null) return null;
        _current = _current.Previous;
        return _current.Song;
    }

    public void Shuffle(int seed)
    {
        if (_count <= 1) return;
        List<Node> nodes = new List<Node>();
        Node current = _head;
        for (int i = 0; i < _count; i++)
        {
            nodes.Add(current);
            current = current.Next;
        }
        Random rng = new Random(seed);
        int n = nodes.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Node value = nodes[k];
            nodes[k] = nodes[n];
            nodes[n] = value;
        }
        for (int i = 0; i < nodes.Count; i++)
        {
            nodes[i].Next = nodes[(i + 1) % nodes.Count];
            nodes[i].Previous = nodes[(i - 1 + nodes.Count) % nodes.Count];
        }

        _head = nodes[0];
        _tail = nodes[nodes.Count - 1];
        _current = _head;
    }

    public string ExportToJson()
    {
        List<string> titles = new List<string>();
        if (_head != null)
        {
            Node current = _head;
            for (int i = 0; i < _count; i++)
            {
                titles.Add(current.Song.Title);
                current = current.Next;
            }
        }
        return JsonSerializer.Serialize(titles, new JsonSerializerOptions { WriteIndented = true });
    }

    public void PrintPlaylist()
    {
        if (_head == null)
        {
            Console.WriteLine("La playlist está vacía.");
            return;
        }

        Node current = _head;
        for (int i = 0; i < _count; i++)
        {
            Console.WriteLine($"{i + 1}. {current.Song}");
            current = current.Next;
        }
    }
}