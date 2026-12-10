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

    public class CreateTagResultItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag name (backfilled from the request parameter Tags[].Name)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// Tag ID. It is non-zero when Result=1, and 0 when Result=2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// Status code of the processing result. 1-Success (including reuse of the same name), 2-Failure.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public long? Result{ get; set; }

        /// <summary>
        /// Indicates whether it is newly added this time. True-Newly created this time, false-Reused because the same name already exists.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAdd")]
        public bool? IsNewAdd{ get; set; }

        /// <summary>
        /// Error code of the failure (non-empty when Result=2)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public string ErrorCode{ get; set; }

        /// <summary>
        /// Error message of the failure (non-empty when Result=2)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// Creation result of tag values under this tag (the order corresponds to the request parameter Tags[i].TagValues[])
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public CreateTagValueResultItem[] TagValues{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "IsNewAdd", this.IsNewAdd);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
        }
    }
}

