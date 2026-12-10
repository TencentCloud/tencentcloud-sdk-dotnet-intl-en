/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class AiRecognitionResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type. Valid values:
        /// <li>FaceRecognition: face recognition.</li>
        /// <li>AsrWordsRecognition: speech keyword recognition.</li>
        /// <li>OcrWordsRecognition: text keyword recognition.</li>
        /// <li>AsrFullTextRecognition: full speech recognition.</li>
        /// <li>OcrFullTextRecognition: full text recognition.</li>
        /// <li>TransTextRecognition: speech translation</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Face recognition result, which is valid when Type is 
        /// Valid for FaceRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceTask")]
        public AiRecognitionTaskFaceResult FaceTask{ get; set; }

        /// <summary>
        /// Speech keyword recognition result, which is valid when Type is
        /// Valid when set to AsrWordsRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrWordsTask")]
        public AiRecognitionTaskAsrWordsResult AsrWordsTask{ get; set; }

        /// <summary>
        /// Full speech recognition result. When Type is
        /// Valid when AsrFullTextRecognition is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrFullTextTask")]
        public AiRecognitionTaskAsrFullTextResult AsrFullTextTask{ get; set; }

        /// <summary>
        /// Text keyword recognition result. When Type is
        /// Valid when set to OcrWordsRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrWordsTask")]
        public AiRecognitionTaskOcrWordsResult OcrWordsTask{ get; set; }

        /// <summary>
        /// Full text recognition result. When Type is
        /// Valid when OcrFullTextRecognition is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrFullTextTask")]
        public AiRecognitionTaskOcrFullTextResult OcrFullTextTask{ get; set; }

        /// <summary>
        /// Translation result. When Type is
        /// 
        /// Valid when set to TransTextRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransTextTask")]
        public AiRecognitionTaskTransTextResult TransTextTask{ get; set; }

        /// <summary>
        /// Object recognition result, which is valid when Type is
        /// 
        /// Valid for ObjectRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectTask")]
        public AiRecognitionTaskObjectResult ObjectTask{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "FaceTask.", this.FaceTask);
            this.SetParamObj(map, prefix + "AsrWordsTask.", this.AsrWordsTask);
            this.SetParamObj(map, prefix + "AsrFullTextTask.", this.AsrFullTextTask);
            this.SetParamObj(map, prefix + "OcrWordsTask.", this.OcrWordsTask);
            this.SetParamObj(map, prefix + "OcrFullTextTask.", this.OcrFullTextTask);
            this.SetParamObj(map, prefix + "TransTextTask.", this.TransTextTask);
            this.SetParamObj(map, prefix + "ObjectTask.", this.ObjectTask);
        }
    }
}

