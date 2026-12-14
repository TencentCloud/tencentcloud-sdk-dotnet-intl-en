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

    public class LocationUpdate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Update type. Valid values: modify_location_name, modify_location_comment, and modify_location_properties.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateType")]
        public string UpdateType{ get; set; }

        /// <summary>
        /// New note. This parameter is optional and is used when UpdateType is modify_location_comment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewComment")]
        public string NewComment{ get; set; }

        /// <summary>
        /// List of property key-value pairs to add or modify. This parameter is optional and is used when UpdateType is modify_location_properties.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetProperties")]
        public KVPair[] SetProperties{ get; set; }

        /// <summary>
        /// List of property keys to remove. This parameter is optional and is used when UpdateType is modify_location_properties.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveProperties")]
        public string[] RemoveProperties{ get; set; }

        /// <summary>
        /// New name. This parameter is optional and is used when UpdateType is modify_location_name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewName")]
        public string NewName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UpdateType", this.UpdateType);
            this.SetParamSimple(map, prefix + "NewComment", this.NewComment);
            this.SetParamArrayObj(map, prefix + "SetProperties.", this.SetProperties);
            this.SetParamArraySimple(map, prefix + "RemoveProperties.", this.RemoveProperties);
            this.SetParamSimple(map, prefix + "NewName", this.NewName);
        }
    }
}

