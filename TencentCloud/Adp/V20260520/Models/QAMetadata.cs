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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class QAMetadata : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Answer</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Answer")]
        public string Answer{ get; set; }

        /// <summary>
        /// <p>QA characters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaCharCount")]
        public string QaCharCount{ get; set; }

        /// <summary>
        /// <p>QA size (byte, including similar questions)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaSize")]
        public string QaSize{ get; set; }

        /// <summary>
        /// <p>Query</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>Metadata reference field name list (for displaying which QA categories and attributes are set as metadata)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefFieldNameList")]
        public string[] RefFieldNameList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Answer", this.Answer);
            this.SetParamSimple(map, prefix + "QaCharCount", this.QaCharCount);
            this.SetParamSimple(map, prefix + "QaSize", this.QaSize);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamArraySimple(map, prefix + "RefFieldNameList.", this.RefFieldNameList);
        }
    }
}

