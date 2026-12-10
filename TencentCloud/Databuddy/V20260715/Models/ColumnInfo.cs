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

    public class ColumnInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Field name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Field type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Field description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// Field setting.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldSetting")]
        public string FieldSetting{ get; set; }

        /// <summary>
        /// Indicates whether it is a primary key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPrimaryKey")]
        public bool? IsPrimaryKey{ get; set; }

        /// <summary>
        /// Field policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataMaskStrategyInfo")]
        public DataMaskStrategyInfo DataMaskStrategyInfo{ get; set; }

        /// <summary>
        /// List of field-level tags. Returned only when `FetchOption.FetchTags=true` in the request. Not returned by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public CommonTagInfo[] Tags{ get; set; }

        /// <summary>
        /// Dictionary dimension information associated with the field. Returned only when `FetchOption.FetchDictDimensions=true` in the request. Not returned by default. Empty if the field is not associated with any dictionary dimension.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictDimension")]
        public DictDimensionInfo DictDimension{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "FieldSetting", this.FieldSetting);
            this.SetParamSimple(map, prefix + "IsPrimaryKey", this.IsPrimaryKey);
            this.SetParamObj(map, prefix + "DataMaskStrategyInfo.", this.DataMaskStrategyInfo);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "DictDimension.", this.DictDimension);
        }
    }
}

