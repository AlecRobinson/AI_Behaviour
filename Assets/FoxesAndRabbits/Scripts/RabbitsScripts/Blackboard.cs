using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheKiwiCoder {

    // This is the blackboard container shared between all nodes.
    // Use this to store temporary data that multiple nodes need read and write access to.
    // Add other properties here that make sense for your specific use case.
    [System.Serializable]
    public class Blackboard {
        public Vector3 moveToPosition;
        public GameObject closestFox;

        //Genetics of rabbit
        public string rabbitGender;
        public float rabbitSpeed;
        public int hungryGene;
        public int repoduceGene;
        public int tiredGene;

        //Toggles for rabbit behaviour
        public bool hungry;
        public bool repoduce;
        public bool tired;
        public int hungryCounter;
        public int repoduceCounter;
        public int tiredCounter;

        public bool atHole;
        public bool generatingGenes = false; //Still a child rabbit
    }
}