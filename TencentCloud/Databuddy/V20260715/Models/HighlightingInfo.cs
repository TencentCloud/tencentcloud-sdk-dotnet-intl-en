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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class HighlightingInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Asset name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// <p>Asset full name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Code snippet.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeFragments")]
        public Fragment[] CodeFragments{ get; set; }

        /// <summary>
        /// <p>Text snippet.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextFragments")]
        public Fragment[] TextFragments{ get; set; }

        /// <summary>
        /// <p>Tag (deprecated).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>Tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFragments")]
        public TagInfo[] TagFragments{ get; set; }

        /// <summary>
        /// <p>List of alias highlight snippets. Use case: When an asset alias matches a keyword, highlight snippets with <em></em> tags are returned for frontend rendering.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasFragments")]
        public string[] AliasFragments{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamArrayObj(map, prefix + "CodeFragments.", this.CodeFragments);
            this.SetParamArrayObj(map, prefix + "TextFragments.", this.TextFragments);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "TagFragments.", this.TagFragments);
            this.SetParamArraySimple(map, prefix + "AliasFragments.", this.AliasFragments);
        }
    }
}

