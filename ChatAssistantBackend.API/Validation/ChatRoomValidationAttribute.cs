using System.ComponentModel.DataAnnotations;

namespace ChatAssistantBackend.API.Validation
{
    public class ChatRoomValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null) return false;

            // Use reflection to get IsChatGroup and related properties
            var type = value.GetType();
            var isChatGroupProperty = type.GetProperty("IsChatGroup");
            var chatGroupNameProperty = type.GetProperty("ChatGroupName");
            var chatPersonNameProperty = type.GetProperty("ChatPersonName");
            var chatPersonEmailProperty = type.GetProperty("ChatPersonEmail");

            if (isChatGroupProperty == null) return false;

            var isChatGroup = (bool)(isChatGroupProperty.GetValue(value) ?? false);

            if (isChatGroup)
            {
                // For group chats: ChatGroupName is required, person fields must be null
                var chatGroupName = chatGroupNameProperty?.GetValue(value) as string;
                if (string.IsNullOrWhiteSpace(chatGroupName))
                {
                    ErrorMessage = "ChatGroupName is required when IsChatGroup is true";
                    return false;
                }

                var invalidFields = new List<string>();

                var chatPersonEmail = chatPersonEmailProperty?.GetValue(value) as string;
                var chatPersonName = chatPersonNameProperty?.GetValue(value) as string;

                if (!string.IsNullOrWhiteSpace(chatPersonEmail))
                {
                    invalidFields.Add("ChatPersonEmail");
                }

                if (!string.IsNullOrWhiteSpace(chatPersonName))
                {
                    invalidFields.Add("ChatPersonName");
                }

                if (invalidFields.Any())
                {
                    var fieldList = string.Join(", ", invalidFields);
                    ErrorMessage = $"{fieldList} must be null when IsChatGroup is true";
                    return false;
                }
            }
            else
            {
                // For person chats: ChatPersonName and ChatPersonEmail are required, ChatGroupName must be null
                var chatPersonName = chatPersonNameProperty?.GetValue(value) as string;
                var chatPersonEmail = chatPersonEmailProperty?.GetValue(value) as string;

                var missingFields = new List<string>();

                if (string.IsNullOrWhiteSpace(chatPersonEmail))
                {
                    missingFields.Add("ChatPersonEmail");
                }

                if (string.IsNullOrWhiteSpace(chatPersonName))
                {
                    missingFields.Add("ChatPersonName");
                }

                if (missingFields.Any())
                {
                    var fieldList = string.Join(", ", missingFields);
                    ErrorMessage = $"{fieldList} are required when IsChatGroup is false";
                    return false;
                }

                var chatGroupName = chatGroupNameProperty?.GetValue(value) as string;
                if (!string.IsNullOrWhiteSpace(chatGroupName))
                {
                    ErrorMessage = "ChatGroupName must be null when IsChatGroup is false";
                    return false;
                }
            }

            return true;
        }
    }
}