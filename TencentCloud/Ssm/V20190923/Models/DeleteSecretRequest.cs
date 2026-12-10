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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class DeleteSecretRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Specifies the name of the credential to delete.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>Specifies the scheduled deletion date, in days. 0 (default) indicates immediate deletion, and 1-30 indicates the number of days to retain before permanent deletion.<br>When the credential type is SSH key pair credential, this field can only be set to 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecoveryWindowInDays")]
        public ulong? RecoveryWindowInDays{ get; set; }

        /// <summary>
        /// <p>This field is valid when the credential type is SSH key pair credential. Valid values:<br>True -- Cleans up not only the SSH key information stored in this credential, but also the SSH key pair on the CVM side. Note that if the SSH key is bound to a CVM instance at this time, the cleanup will fail.<br>False -- Cleans up only the SSH key information stored in this credential, and does not clean up on the CVM side.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CleanSSHKey")]
        public bool? CleanSSHKey{ get; set; }

        /// <summary>
        /// <p>Deletion mode</p><p>Valid values:</p><ul><li>0: Deletes only the credential.</li><li>1: Deletes both the credential and the account.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteMode")]
        public ulong? DeleteMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "RecoveryWindowInDays", this.RecoveryWindowInDays);
            this.SetParamSimple(map, prefix + "CleanSSHKey", this.CleanSSHKey);
            this.SetParamSimple(map, prefix + "DeleteMode", this.DeleteMode);
        }
    }
}

