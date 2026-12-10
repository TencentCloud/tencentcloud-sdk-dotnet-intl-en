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

    public class AttachAssetTagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Asset type (required), such as TABLE and VIEW. Source: Items[].AssetType returned by SearchAsset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Asset global ID (required). Source: Items[].AssetGuid returned by SearchAsset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }

        /// <summary>
        /// List of asset-level tags (optional). A single asset can have up to 50 tags.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public AttachTagInfo[] Tags{ get; set; }

        /// <summary>
        /// List of field-level tags (optional). If TagId=-1, the tag is considered a clearing marker.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldTags")]
        public AssetFieldTagInfo[] FieldTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "FieldTags.", this.FieldTags);
        }
    }
}

