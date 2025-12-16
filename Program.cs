using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InfluenceScoreProject
{
    public class Graph
    {
        public bool Weighted;
        public Dictionary<string, List<(string, double)>> AdjList;

        public Graph(bool weighted)
        {
            Weighted = weighted;
            AdjList = new Dictionary<string, List<(string, double)>>();
        }

        public void AddEdge(string a, string b, double w = 1)
        {
            if (!AdjList.ContainsKey(a)) AdjList[a] = new List<(string, double)>();

            if (!AdjList.ContainsKey(b)) AdjList[b] = new List<(string, double)>();

            AdjList[a].Add((b, w));
            AdjList[b].Add((a, w));
        }

        public static Graph LoadCSV(string filepath, bool weighted)
        {
            var g = new Graph(weighted);
            bool isFirstLine = true;

            foreach (var line in File.ReadLines(filepath))
            {
                if (weighted && isFirstLine)
                {
                    isFirstLine = false;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');

                string u = parts[0].Trim();
                string v = parts[1].Trim();

                if (weighted)
                {
                    double w = double.Parse(parts[2].Trim());
                    g.AddEdge(u, v, w);
                }
            }

            return g;
        }

        public Dictionary<string, double> BFS(string start)
        {
            var dist = AdjList.Keys.ToDictionary(node => node, node => double.PositiveInfinity);

            var q = new Queue<string>();
            dist[start] = 0;
            q.Enqueue(start);

            while (q.Count >0)
            {
                string current = q.Dequeue();

                foreach (var (nbr, _) in AdjList[current])
                {
                    if (double.IsInfinity(dist[nbr]))
                    {
                        dist[nbr] = dist[current] + 1;
                        q.Enqueue(nbr);
                    }
                }
            }

            return dist;
        }

        public Dictionary<string, double> WeightedPath(string start)
        {
            var dist = AdjList.Keys.ToDictionary(node => node, node => double.PositiveInfinity);
            dist[start] = 0;

            var pq = new PriorityQueue<string, double>();
            pq.Enqueue(start, 0);

            while (pq.Count > 0)
            {
                string current = pq.Dequeue();

                foreach (var (nbr, w) in  AdjList[current])
                {
                    double nd = dist[current] + w;
                    if (nd < dist[nbr])
                    {
                        dist [nbr] = nd;
                        pq.Enqueue(nbr, nd);
                    }
                }
            }

            return dist;
        }

        public double InfluenceScore(string node)
        {
            Dictionary<string, double> dist;

            if (Weighted)
                dist = WeightedPath(node);

            else
                dist = BFS(node);

            double sum = dist.Where(p => p.Key != node).Sum(p => p.Value);

            if (sum == 0)
                return 0;

            return (AdjList.Count - 1) / sum;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Influence Score Project");

            string unweightedFile = "unweighted_network.csv";
            string weightedFile = "weighted_network.csv";

            Console.WriteLine("\nLoading unweighted file");
            var g1 = Graph.LoadCSV(unweightedFile, false);

            Console.WriteLine("\nInfluence Scores (unweighted): ");

            foreach (var node in g1.AdjList.Keys)
            {
                Console.WriteLine($"{node}: {g1.InfluenceScore(node)}");
            }

            Console.WriteLine("\n-------------------------------------\n");

            Console.WriteLine("Loading weighted file");
            var g2 = Graph.LoadCSV(weightedFile, true);

            Console.WriteLine("\nInfluence scores (weighted): ");
            foreach (var node in g2.AdjList.Keys)
            {
                Console.WriteLine($"{node}: {g2.InfluenceScore(node)}");
            }

            Console.WriteLine("Done!");
        }
    }
}