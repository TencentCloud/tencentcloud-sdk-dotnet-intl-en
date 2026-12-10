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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class SearchMediaBySemanticsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p><b>VOD <a href="https://www.tencentcloud.com/document/product/266/14574?from_cn_redirect=1">application</a> ID. Customers who activate VOD on or after December 25, 2023 must set this field to the application ID when accessing resources in a VOD application (whether the default application or a newly created application).</b></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>Content to search for</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>Image FileId to search for.</p><p>Input restriction: The media asset must be of the <strong>image</strong> type, and this parameter, <code>Text</code>, and <code>Url</code> are <strong>mutually exclusive and only one of them can be specified</strong>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>Image Url to search for.</p><p>Input restriction: The Url must point to an <strong>image</strong>, and this parameter, <code>Text</code>, and <code>FileId</code> are <strong>mutually exclusive and only one of them can be specified</strong>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>Knowledge base ID. If this parameter is left empty, the default knowledge base is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseId")]
        public string KnowledgeBaseId{ get; set; }

        /// <summary>
        /// <p>Number of records to return. Default value: 20.</p><p>Value range: [1, 100]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>File type. Match any element in the set: <li>Video: video file</li> <li>Audio: audio file</li> <li>Image: image file</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Categories")]
        public string[] Categories{ get; set; }

        /// <summary>
        /// <p>Set of category IDs. Match the categories with the specified IDs and all their subcategories.</p><li>Array length limit: 10.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassIds")]
        public long?[] ClassIds{ get; set; }

        /// <summary>
        /// <p>Set of tags. Match any element in the set.</p><p>Input restriction: Length limit of a single tag: 32 characters. Array length limit: 16.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>Set of persons. Match segments where all the specified persons appear.</p><p>Input restriction: Array length limit: 16</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persons")]
        public string[] Persons{ get; set; }

        /// <summary>
        /// <p>Type of task to search for. Valid values:</p><ul><li>AiAnalysis.DescriptionTask </li><li>SmartSubtitle.AsrFullTextTask</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTypes")]
        public string[] TaskTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "KnowledgeBaseId", this.KnowledgeBaseId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "Categories.", this.Categories);
            this.SetParamArraySimple(map, prefix + "ClassIds.", this.ClassIds);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamArraySimple(map, prefix + "Persons.", this.Persons);
            this.SetParamArraySimple(map, prefix + "TaskTypes.", this.TaskTypes);
        }
    }
}

