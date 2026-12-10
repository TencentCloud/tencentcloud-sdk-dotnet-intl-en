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

    public class QASummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Category path (including category ID, category ID path from the root node, and category name path)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryPath")]
        public CategoryPath CategoryPath{ get; set; }

        /// <summary>
        /// <p>Knowledge effective scope</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeScope")]
        public KnowledgeScope KnowledgeScope{ get; set; }

        /// <summary>
        /// <p>Lifecycle information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lifecycle")]
        public QALifecycle Lifecycle{ get; set; }

        /// <summary>
        /// <p>Meta information (question/answer/size statistics)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public QAMetadata Metadata{ get; set; }

        /// <summary>
        /// <p>Operator information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorInfo")]
        public QAOperator OperatorInfo{ get; set; }

        /// <summary>
        /// <p>QA ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaId")]
        public string QaId{ get; set; }

        /// <summary>
        /// <p>Similar question statistics</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimilarQuestion")]
        public SimilarQuestionStat SimilarQuestion{ get; set; }

        /// <summary>
        /// <p>Source information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInfo")]
        public QASourceInfo SourceInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "CategoryPath.", this.CategoryPath);
            this.SetParamObj(map, prefix + "KnowledgeScope.", this.KnowledgeScope);
            this.SetParamObj(map, prefix + "Lifecycle.", this.Lifecycle);
            this.SetParamObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamObj(map, prefix + "OperatorInfo.", this.OperatorInfo);
            this.SetParamSimple(map, prefix + "QaId", this.QaId);
            this.SetParamObj(map, prefix + "SimilarQuestion.", this.SimilarQuestion);
            this.SetParamObj(map, prefix + "SourceInfo.", this.SourceInfo);
        }
    }
}

