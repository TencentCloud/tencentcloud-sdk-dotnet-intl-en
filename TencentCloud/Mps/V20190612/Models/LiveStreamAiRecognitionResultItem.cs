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

    public class LiveStreamAiRecognitionResultItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Result type. Valid values:
        /// <li>FaceRecognition: face recognition.</li>
        /// <li>AsrWordsRecognition: speech keyword recognition.</li>
        /// <li>OcrWordsRecognition: text keyword recognition.</li>
        /// <li>AsrFullTextRecognition: full speech recognition.</li>
        /// <li>OcrFullTextRecognition: full text recognition.</li>
        /// <li>TransTextRecognition: speech translation</li>
        /// <li>ObjectRecognition: object detection.</li>
        /// <li>TagRecognition: highlights marking.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Face recognition result, which is valid when Type is
        /// Valid for FaceRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceRecognitionResultSet")]
        public LiveStreamFaceRecognitionResult[] FaceRecognitionResultSet{ get; set; }

        /// <summary>
        /// Speech keyword recognition result. When Type is
        /// Valid when AsrWordsRecognition is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrWordsRecognitionResultSet")]
        public LiveStreamAsrWordsRecognitionResult[] AsrWordsRecognitionResultSet{ get; set; }

        /// <summary>
        /// Text keyword recognition result. When Type is
        /// Valid for OcrWordsRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrWordsRecognitionResultSet")]
        public LiveStreamOcrWordsRecognitionResult[] OcrWordsRecognitionResultSet{ get; set; }

        /// <summary>
        /// Full speech recognition result. When Type is
        /// Valid when AsrFullTextRecognition is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrFullTextRecognitionResultSet")]
        public LiveStreamAsrFullTextRecognitionResult[] AsrFullTextRecognitionResultSet{ get; set; }

        /// <summary>
        /// Full text recognition result. This parameter is returned only when `Type` is set to
        /// Valid for OcrFullTextRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrFullTextRecognitionResultSet")]
        public LiveStreamOcrFullTextRecognitionResult[] OcrFullTextRecognitionResultSet{ get; set; }

        /// <summary>
        /// Translation result. Valid when Type is TransTextRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransTextRecognitionResultSet")]
        public LiveStreamTransTextRecognitionResult[] TransTextRecognitionResultSet{ get; set; }

        /// <summary>
        /// Object recognition result, which is valid when Type is ObjectRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectRecognitionResultSet")]
        public LiveStreamObjectRecognitionResult[] ObjectRecognitionResultSet{ get; set; }

        /// <summary>
        /// Marking point result. Valid when Type is TagRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagRecognitionResultSet")]
        public LiveStreamTagRecognitionResult[] TagRecognitionResultSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "FaceRecognitionResultSet.", this.FaceRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "AsrWordsRecognitionResultSet.", this.AsrWordsRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "OcrWordsRecognitionResultSet.", this.OcrWordsRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "AsrFullTextRecognitionResultSet.", this.AsrFullTextRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "OcrFullTextRecognitionResultSet.", this.OcrFullTextRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "TransTextRecognitionResultSet.", this.TransTextRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "ObjectRecognitionResultSet.", this.ObjectRecognitionResultSet);
            this.SetParamArrayObj(map, prefix + "TagRecognitionResultSet.", this.TagRecognitionResultSet);
        }
    }
}

