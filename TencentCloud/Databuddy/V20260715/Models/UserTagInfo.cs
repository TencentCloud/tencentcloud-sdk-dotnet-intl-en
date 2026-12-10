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

    public class UserTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tag dimension ID. Required in ID-mode write APIs (UpdateWorkspaceUsersTags / UpdateWorkspaceGroupsTags). It can be obtained from the Items[].TagId output parameter of the ListTags API, or obtained after creating a tag through CreateTags. It does not need to be passed in for name-mode APIs (AttachWorkspaceUserTags / DetachWorkspaceUserTags). It is returned in the output parameters of query APIs. If the ID does not exist or has been deleted, the API reports the error TagNotExist.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// <p>Tag name. Required in name-mode APIs (AttachWorkspaceUserTags / DetachWorkspaceUserTags). It does not need to be passed in for ID-mode write APIs (UpdateWorkspaceUsersTags / UpdateWorkspaceGroupsTags), and the server ignores it. It is returned in the output parameters of query APIs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// <p>Set of tag values bound to this tag dimension. For the element structure, see TagValueInfo. In ID-mode write APIs, the TagValueId element is required. In name-mode APIs, the TagValue element is required. It is returned in the output parameters of query APIs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public TagValueInfo[] Values{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamArrayObj(map, prefix + "Values.", this.Values);
        }
    }
}

